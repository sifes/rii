using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Waves;
using UnityEngine;

namespace Rii.Tests.PlayMode
{
    /// <summary>Сценарії T3–T5 з GDD: Рій підлаштовує склад, бюджет і нагороду під гравця.</summary>
    public sealed class AdaptationTests : Level1TestBase
    {
        private readonly List<EnemyKind> _spawned = new List<EnemyKind>();

        protected override void AfterLoad()
        {
            base.AfterLoad();
            _spawned.Clear();
            _session.Waves.WaveStarted += _ => _spawned.Clear();
            _session.Waves.SpawnRequested += _spawned.Add;
        }

        [Test]
        public void T3_OnlyLasers_Wave4HasTwiceMoreShields()
        {
            PassWaves(4, TowerKind.Laser);

            Assert.That(Spawned(EnemyKind.Shield), Is.EqualTo(4));
            Assert.That(Spawned(EnemyKind.Bit), Is.EqualTo(10));
        }

        [Test]
        public void OnlyImpulses_Wave4BringsJumpers()
        {
            PassWaves(4, TowerKind.Impulse);

            Assert.That(Spawned(EnemyKind.Jumper), Is.EqualTo(5));
            Assert.That(Spawned(EnemyKind.Shield), Is.EqualTo(2));
        }

        [Test]
        public void T4_ThreeLivesLost_NextBudgetSmallerThanUsual()
        {
            PassWaves(3, TowerKind.Laser);

            _session.Waves.StartWaveNow();
            _session.Lives.Lose(3);
            PassWave();

            Assert.That(_session.Waves.Wave, Is.EqualTo(5));
            Assert.That(_session.Planner.Purchases(5).Budget, Is.EqualTo(234), "Без втрат було б 260");
        }

        [Test]
        public void T5_Dominating_BiggerWaveAndRewardForOneWave()
        {
            // Чотири Лазери дають на 4-й хвилі запас оборони понад 1,5.
            _session.Wallet.Add(1000);
            foreach (var x in new[] { 5, 6, 7, 8 })
                Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(x, 6)), Is.True);
            PassWaves(4, TowerKind.Impulse);
            Assert.That(_session.Planner.Purchases(5).Budget, Is.EqualTo(286));

            var gold = _session.Wallet.Gold;
            _session.Waves.StartWaveNow();
            _session.Lives.Lose(1);
            PassWave();
            var reward = UsualReward();
            Assert.That(_session.Wallet.Gold - gold, Is.EqualTo(reward + reward / 10 + 25));

            // Одне втрачене життя — рівновага: k лишається, а надбавка зникає.
            gold = _session.Wallet.Gold;
            PassWave();
            Assert.That(_session.Wallet.Gold - gold, Is.EqualTo(UsualReward() + 25));
        }

        [Test]
        public void EveryWave_SpendsBudget_ThenBuildPhase()
        {
            while (_session.Waves.Wave < _session.Waves.TotalWaves)
            {
                var wave = _session.Waves.Wave;
                var budget = _session.Planner.Purchases(wave).Budget;
                PassWave(TowerKind.Laser);

                // Групу куплено одразу, тож один Рійок коштує частку її ціни.
                var spent = _spawned.Select(_session.EnemyConfigOf).Sum(config => (float)config.BudgetCost / config.GroupSize);
                Assert.That(budget - spent, Is.InRange(0f, 9.01f), $"Хвиля {wave}");
                Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Build));
            }
        }

        private void PassWaves(int count, TowerKind killer)
        {
            for (var i = 0; i < count; i++)
                PassWave(killer);
        }

        private int Spawned(EnemyKind kind) => _spawned.Count(spawned => spawned == kind);

        private int UsualReward() => _spawned.Sum(kind => _session.EnemyConfigOf(kind).Reward);
    }
}
