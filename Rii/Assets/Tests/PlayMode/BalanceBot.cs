using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using Rii.Economy;
using Rii.Game;
using Rii.Game.Config;
using Rii.Game.Towers;
using UnityEngine;

namespace Rii.Tests.PlayMode
{
    /// <summary>
    /// Бот, що проходить рівень за правилами гри: ті самі гроші, той самий пунктир.
    /// Час веде сам, тому однакова гра завжди дає однаковий результат.
    /// </summary>
    public sealed class BalanceBot
    {
        private const float Step = 1f / 60f;
        private const int MaxSteps = 400000;
        private const int StepsBetweenPurchases = 10;
        private const int StepsPerFrame = 20000;
        private const int TowersBeforeMiners = 3;

        // Кут біля входу, де не стоїть жодна стіна змійки.
        private static readonly Vector2Int[] MinerCells =
        {
            new Vector2Int(0, 8), new Vector2Int(1, 8), new Vector2Int(2, 8), new Vector2Int(0, 7), new Vector2Int(1, 7),
        };

        /// <summary>
        /// Одна гра мало що каже: вежа на клітинку лівіше може змінити весь її хід.
        /// Тому «за пунктиром» граємо кілька разів із різними улюбленими місцями.
        /// </summary>
        public static readonly int[] FavoriteColumns = { 8, 5, 11, 3, 13, 6, 10, 7, 1, 14 };

        private static readonly TowerKind[] OnlyLasers = { TowerKind.Laser };

        private static readonly TowerKind[] Mixed =
        {
            TowerKind.Laser, TowerKind.Laser, TowerKind.Impulse, TowerKind.Laser, TowerKind.Lag, TowerKind.Impulse,
        };

        public static readonly Strategy[] Strategies =
        {
            new Strategy("змійка, самі Лазери", OnlyLasers, 0, false),
            new Strategy("змійка, різні вежі", Mixed, 0, false),
            new Strategy("змійка, різні вежі й Майнери", Mixed, MinerCells.Length, false),
            new Strategy("за пунктиром, самі Лазери", OnlyLasers, 0, true),
            new Strategy("за пунктиром, різні вежі", Mixed, 0, true),
            new Strategy("за пунктиром, різні вежі й Майнери", Mixed, MinerCells.Length, true),
        };

        private readonly GameSession _session;
        private readonly Strategy _strategy;
        private readonly int _favoriteColumn;
        private readonly List<Vector2Int> _snake = SnakeCells();
        private readonly List<string> _log = new List<string>();
        private int _turn;
        private int _miners;

        /// <param name="favoriteColumn">За рівних умов бот «за пунктиром» ставить вежу ближче до цього стовпця.</param>
        public BalanceBot(GameSession session, Strategy strategy, int favoriteColumn)
        {
            _favoriteColumn = favoriteColumn;
            _session = session;
            _strategy = strategy;
        }

        /// <summary>Хід гри: рядок на кожну хвилю.</summary>
        public IReadOnlyList<string> Log => _log;

        public int Placed { get; private set; }
        public int Upgraded { get; private set; }
        public int Miners => _miners;

        public IEnumerator Play()
        {
            var lastWave = 1;
            _log.Add("хвиля; k; стан; контрпік; життя після; золото після");
            var intent = Describe();

            for (var i = 0; i < MaxSteps && !_session.Waves.IsFinished; i++)
            {
                if (i % StepsBetweenPurchases == 0)
                    GoShopping();

                _session.WaveRunner.Tick(Step);
                foreach (var enemy in _session.Enemies.Alive.ToArray())
                    enemy.Tick(Step);
                foreach (var tower in _session.TowerBuilder.Towers)
                    tower.Tick(Step);

                if (_session.Waves.Wave != lastWave || _session.Waves.IsFinished)
                {
                    _log.Add($"{intent}; {_session.Lives.Current}; {_session.Wallet.Gold}");
                    lastWave = _session.Waves.Wave;
                    intent = Describe();
                }
                if (i % StepsPerFrame == 0)
                    yield return null;
            }

            Assert.That(_session.Waves.IsFinished, Is.True, "Бот не дограв рівень");
        }

        private void GoShopping()
        {
            while (true)
            {
                if (Placed >= TowersBeforeMiners && _miners < _strategy.Miners)
                {
                    if (!TryBuy(TowerKind.Miner, MinerCells[_miners]))
                        return;
                    _miners++;
                    continue;
                }

                var kind = _strategy.Pattern[_turn % _strategy.Pattern.Length];
                if (!(_strategy.FollowsRoute ? BuyByRoute(kind) : BuyBySnake(kind)))
                    return;
                _turn++;
            }
        }

        // Стала схема: коли стіни скінчилися, бот покращує вежі в тому ж порядку.
        private bool BuyBySnake(TowerKind kind)
        {
            if (_turn < _snake.Count)
            {
                if (!TryBuy(kind, _snake[_turn]))
                    return false;
                Placed++;
                return true;
            }
            return Towers(kind).Where(tower => !tower.Level.IsMax).OrderBy(tower => tower.Level.Current).Take(1).Any(TryUpgrade);
        }

        /// <summary>
        /// Нова вежа чи покращення наявної: бере те, що дає більше сили на одиницю золота
        /// з урахуванням того, до якої частини пунктиру вежа дістає.
        /// </summary>
        private bool BuyByRoute(TowerKind kind)
        {
            var config = ConfigOf(kind);
            var best = Towers(kind).Where(tower => !tower.Level.IsMax)
                .Select(tower => (Tower: tower, Value: Reach(tower.Cell, config) * (config.Upgrades.GainPercent / 100f) / tower.Level.UpgradeCost))
                .OrderByDescending(item => item.Value)
                .FirstOrDefault();

            foreach (var cell in CellsByRoute(config))
            {
                if (best.Tower != null && best.Value > Reach(cell, config) / (float)config.Cost)
                    break;
                if (!_session.Wallet.CanAfford(config.Cost))
                    return false;
                if (!TryBuy(kind, cell))
                    continue;
                Placed++;
                return true;
            }
            return best.Tower != null && TryUpgrade(best.Tower);
        }

        private IEnumerable<Tower> Towers(TowerKind kind) =>
            _session.TowerBuilder.Towers.Where(tower => tower.Config.Kind == kind).ToArray();

        private int Reach(Vector2Int cell, TowerConfig config) =>
            _session.Route.Count(step => Vector2Int.Distance(step, cell) <= config.Range);

        /// <summary>Вільні клітинки поза пунктиром: спершу ті, звідки вежа дістає до найбільшої його частини.</summary>
        private IEnumerable<Vector2Int> CellsByRoute(TowerConfig config)
        {
            var grid = _session.Grid;
            return Enumerable.Range(0, grid.Width * grid.Height)
                .Select(i => new Vector2Int(i % grid.Width, i / grid.Width))
                .Where(cell => !grid.IsBlocked(cell) && !_session.Route.Contains(cell))
                .Select(cell => (Cell: cell, Reach: Reach(cell, config)))
                .Where(item => item.Reach > 0)
                .OrderByDescending(item => item.Reach)
                .ThenBy(item => Mathf.Abs(item.Cell.x - _favoriteColumn))
                .Select(item => item.Cell)
                .ToArray();
        }

        private bool TryBuy(TowerKind kind, Vector2Int cell)
        {
            var config = ConfigOf(kind);
            if (!_session.Wallet.CanAfford(config.Cost))
                return false;

            _session.TowerBuilder.Select(config);
            return _session.TowerBuilder.TryPlace(cell);
        }

        private bool TryUpgrade(Tower tower)
        {
            _session.Inspector.Inspect(tower.Cell);
            if (!_session.Inspector.TryUpgrade())
                return false;
            Upgraded++;
            return true;
        }

        private TowerConfig ConfigOf(TowerKind kind) => _session.TowerConfigs.First(config => config.Kind == kind);

        private string Describe()
        {
            var wave = _session.Waves.Wave;
            var director = _session.Director;
            var extra = _session.Planner.Purchases(wave).CounterCount;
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

        /// <summary>Що бот купує і де ставить.</summary>
        public sealed class Strategy
        {
            public Strategy(string name, TowerKind[] pattern, int miners, bool followsRoute)
            {
                Name = name;
                Pattern = pattern;
                Miners = miners;
                FollowsRoute = followsRoute;
            }

            public string Name { get; }
            public TowerKind[] Pattern { get; }
            public int Miners { get; }

            /// <summary>true — будує біля прогнозованого маршруту, false — за сталою схемою.</summary>
            public bool FollowsRoute { get; }
        }
    }
}
