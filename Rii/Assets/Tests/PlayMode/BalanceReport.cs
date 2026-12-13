using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Rii.Game;
using Rii.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Rii.Tests.PlayMode
{
    /// <summary>
    /// Бот проходить рівень 1 п'ятьма стратегіями на трьох складностях і пише хід гри в Logs/balance.txt.
    /// «Змійка» будує за сталою схемою й не зважає на Рій, «за пунктиром» — біля прогнозованого маршруту.
    /// Нічого не перевіряє, лише дає числа для балансу, тому запускається тільки вручну.
    /// </summary>
    [Explicit("Звіт для балансу: бот грає п'ятнадцять ігор")]
    public sealed class BalanceReport : SceneTestBase
    {
        private const float Step = 1f / 60f;
        private const int MaxSteps = 400000;
        private const int StepsBetweenPurchases = 10;
        private const int StepsPerFrame = 20000;
        private const int MinersLimit = 5;
        private const int TowersBeforeMiners = 3;

        private static readonly TowerKind[] OnlyLasers = { TowerKind.Laser };

        private static readonly TowerKind[] Mixed =
        {
            TowerKind.Laser, TowerKind.Laser, TowerKind.Impulse, TowerKind.Laser, TowerKind.Lag, TowerKind.Impulse,
        };

        private static readonly (string Name, TowerKind[] Pattern, int Miners, bool FollowsRoute)[] Strategies =
        {
            ("змійка, самі Лазери", OnlyLasers, 0, false),
            ("змійка, різні вежі", Mixed, 0, false),
            ("змійка, різні вежі й Майнери", Mixed, MinersLimit, false),
            ("за пунктиром, самі Лазери", OnlyLasers, 0, true),
            ("за пунктиром, різні вежі", Mixed, 0, true),
        };

        private readonly List<string> _report = new List<string>();

        protected override string SceneName => "Level1_Gateway";

        [TearDown]
        public void ResumeTime() => Time.timeScale = 1f;

        [UnityTest, Timeout(900000)]
        public IEnumerator PlayAllStrategies()
        {
            foreach (Difficulty difficulty in Enum.GetValues(typeof(Difficulty)))
            foreach (var (name, pattern, miners, followsRoute) in Strategies)
            {
                Settings.Difficulty = difficulty;
                yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
                yield return null;
                // Час веде бот, кадри гри на нього не впливають.
                Time.timeScale = 0f;

                _report.Add($"=== {difficulty}, {name}");
                yield return Play(Object.FindFirstObjectByType<GameSession>(), pattern, miners, followsRoute);
                _report.Add(string.Empty);
                File.WriteAllLines(Path.Combine(Application.dataPath, "..", "Logs", "balance.txt"), _report);
            }
        }

        private IEnumerator Play(GameSession session, TowerKind[] pattern, int minersLimit, bool followsRoute)
        {
            var cells = SnakeCells();
            var placed = 0;
            var miners = 0;
            var lastWave = 1;
            _report.Add("хвиля; k; стан; контрпік; життя після; золото після");
            var intent = Describe(session);

            for (var i = 0; i < MaxSteps && !session.Waves.IsFinished; i++)
            {
                if (i % StepsBetweenPurchases == 0)
                    GoShopping();

                session.WaveRunner.Tick(Step);
                foreach (var enemy in session.Enemies.Alive.ToArray())
                    enemy.Tick(Step);
                foreach (var tower in session.TowerBuilder.Towers)
                    tower.Tick(Step);

                if (session.Waves.Wave != lastWave || session.Waves.IsFinished)
                {
                    _report.Add($"{intent}; {session.Lives.Current}; {session.Wallet.Gold}");
                    lastWave = session.Waves.Wave;
                    intent = Describe(session);
                }
                if (i % StepsPerFrame == 0)
                    yield return null;
            }

            Assert.That(session.Waves.IsFinished, Is.True, "Бот не дограв рівень");
            _report.Add($"{session.Waves.Phase}: хвиля {session.Waves.Wave}, життя {session.Lives.Current}, " +
                $"зірки {session.Hud.Result.Stars}, вежі {placed}, Майнери {miners}, " +
                $"зароблено {session.Wallet.TotalEarned}, лишилося {session.Wallet.Gold}");

            void GoShopping()
            {
                while (true)
                {
                    if (placed >= TowersBeforeMiners && miners < minersLimit)
                    {
                        if (!TryBuy(session, TowerKind.Miner, new Vector2Int(miners, 8)))
                            return;
                        miners++;
                    }
                    else
                    {
                        var kind = pattern[placed % pattern.Length];
                        var isPlaced = followsRoute
                            ? CellsByRoute(session, kind).Any(cell => TryBuy(session, kind, cell))
                            : placed < cells.Count && TryBuy(session, kind, cells[placed]);
                        if (!isPlaced)
                            return;
                        placed++;
                    }
                }
            }
        }

        /// <summary>Вільні клітинки поза пунктиром: спершу ті, звідки вежа дістає до найбільшої його частини.</summary>
        private static IEnumerable<Vector2Int> CellsByRoute(GameSession session, TowerKind kind)
        {
            var config = session.TowerConfigs.First(tower => tower.Kind == kind);
            if (!session.Wallet.CanAfford(config.Cost))
                return Enumerable.Empty<Vector2Int>();

            var route = session.Route;
            var grid = session.Grid;
            return Enumerable.Range(0, grid.Width * grid.Height)
                .Select(i => new Vector2Int(i % grid.Width, i / grid.Width))
                .Where(cell => !grid.IsBlocked(cell) && !route.Contains(cell))
                .Select(cell => (Cell: cell, Reach: route.Count(step => Vector2Int.Distance(step, cell) <= config.Range)))
                .Where(item => item.Reach > 0)
                .OrderByDescending(item => item.Reach)
                .ThenBy(item => Mathf.Abs(item.Cell.x - grid.Width / 2))
                .Select(item => item.Cell);
        }

        private static string Describe(GameSession session)
        {
            var wave = session.Waves.Wave;
            var director = session.Director;
            var extra = session.Planner.Purchases(wave).CounterCount;
            var counter = extra > 0 ? $"+{extra} {director.Counter}" : "—";
            return $"{wave}; {director.Factor.ToString("0.00", CultureInfo.InvariantCulture)}; {director.Mood}; {counter}";
        }

        /// <summary>
        /// Змійка: стіни через стовпець, прохід у них то внизу, то вгорі.
        /// Спершу йдуть клітинки біля середини, де Рій ходить від початку.
        /// </summary>
        private static List<Vector2Int> SnakeCells()
        {
            var cells = new List<Vector2Int>();
            foreach (var x in new[] { 6, 8, 4, 10, 12 })
            {
                var gap = x / 2 % 2 == 0 ? 0 : 8;
                cells.AddRange(Enumerable.Range(0, 9)
                    .Where(y => y != gap)
                    .OrderBy(y => Mathf.Abs(y - 4))
                    .Select(y => new Vector2Int(x, y)));
            }
            return cells;
        }

        private static bool TryBuy(GameSession session, TowerKind kind, Vector2Int cell)
        {
            var config = session.TowerConfigs.First(tower => tower.Kind == kind);
            if (!session.Wallet.CanAfford(config.Cost))
                return false;

            session.TowerBuilder.Select(config);
            return session.TowerBuilder.TryPlace(cell);
        }
    }
}
