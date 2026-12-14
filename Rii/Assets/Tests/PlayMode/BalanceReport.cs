using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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
    /// Бот проходить рівень 1 усіма стратегіями на трьох складностях і пише хід гри в Logs/balance.txt,
    /// а середні підсумки — у Logs/balance-summary.txt.
    /// «Змійка» будує за сталою схемою й не зважає на Рій, «за пунктиром» — біля прогнозованого маршруту.
    /// Нічого не перевіряє, лише дає числа для балансу, тому запускається тільки вручну.
    /// </summary>
    [Explicit("Звіт для балансу: бот грає майже сто ігор")]
    public sealed class BalanceReport : SceneTestBase
    {
        private readonly List<string> _report = new List<string>();
        private readonly List<string> _summary = new List<string> { "складність; стратегія; середні життя; перемоги; результати; золото наприкінці" };

        protected override string SceneName => "Level1_Gateway";

        [TearDown]
        public void ResumeTime() => Time.timeScale = 1f;

        [UnityTest, Timeout(900000)]
        public IEnumerator PlayAllStrategies()
        {
            foreach (Difficulty difficulty in Enum.GetValues(typeof(Difficulty)))
            foreach (var strategy in BalanceBot.Strategies)
            {
                // «Змійка» улюбленого місця не має, тож одна гра каже все.
                var columns = strategy.FollowsRoute ? BalanceBot.FavoriteColumns : new[] { 0 };
                var lives = 0;
                var wins = 0;
                var gold = 0;
                var results = new List<string>();
                foreach (var column in columns)
                {
                    Settings.Difficulty = difficulty;
                    yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
                    yield return null;
                    // Час веде бот, кадри гри на нього не впливають.
                    Time.timeScale = 0f;

                    var session = Object.FindFirstObjectByType<GameSession>();
                    var bot = new BalanceBot(session, strategy, column);
                    yield return bot.Play();

                    var isWin = session.Waves.Phase == WavePhase.Victory;
                    lives += session.Lives.Current;
                    gold += session.Wallet.Gold;
                    wins += isWin ? 1 : 0;
                    results.Add(isWin ? session.Lives.Current.ToString() : $"поразка на {session.Waves.Wave}");
                    Describe(session, bot, $"{difficulty}, {strategy.Name}, стовпець {column}");
                }
                _summary.Add($"{difficulty}; {strategy.Name}; {lives / (float)columns.Length:0.0}; {wins}/{columns.Length}; " +
                    $"{string.Join(", ", results)}; {gold / columns.Length}");
            }

            var logs = Path.Combine(Application.dataPath, "..", "Logs");
            File.WriteAllLines(Path.Combine(logs, "balance.txt"), _report);
            File.WriteAllLines(Path.Combine(logs, "balance-summary.txt"), _summary);
        }

        private void Describe(GameSession session, BalanceBot bot, string title)
        {
            _report.Add($"=== {title}");
            _report.AddRange(bot.Log);
            _report.Add($"{session.Waves.Phase}: хвиля {session.Waves.Wave}, життя {session.Lives.Current}, " +
                $"зірки {session.Hud.Result.Stars}, вежі {bot.Placed}, покращення {bot.Upgraded}, Майнери {bot.Miners}, " +
                $"зароблено {session.Wallet.TotalEarned}, лишилося {session.Wallet.Gold}");
            _report.Add(string.Empty);
        }
    }
}
