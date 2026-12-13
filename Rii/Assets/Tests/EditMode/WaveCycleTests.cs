using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Economy;
using Rii.Waves;

namespace Rii.Tests
{
    public sealed class WaveCycleTests
    {
        private const int StartGold = 300;

        // Хвилі з самих Бітів: цикл не залежить від складу.
        private static readonly Dictionary<EnemyKind, EnemyPrice> BitPrice =
            new Dictionary<EnemyKind, EnemyPrice> { [EnemyKind.Bit] = new EnemyPrice(10) };

        private Wallet _wallet;
        private CoreLives _lives;
        private WaveCycle _cycle;
        private int _spawned;
        private List<int> _ended;
        private List<WavePhase> _phases;

        [SetUp]
        public void SetUp() => Create(new WaveRules());

        // Одна покупка — група з трьох із паузою 0,15 с.
        private void CreateWithGroups() => Create(new WaveRules(),
            new Dictionary<EnemyKind, EnemyPrice> { [EnemyKind.Bit] = new EnemyPrice(10, 3, 0.15f) });

        private void Create(WaveRules rules, Dictionary<EnemyKind, EnemyPrice> prices = null)
        {
            _wallet = new Wallet(StartGold);
            _lives = new CoreLives(20);
            _cycle = new WaveCycle(rules, new MixPlanner(rules, () => new WaveDemand(1f), prices ?? BitPrice, new MixShare[0], bossWave: 0), _wallet, _lives);
            _spawned = 0;
            _ended = new List<int>();
            _phases = new List<WavePhase>();
            _cycle.SpawnRequested += _ => _spawned++;
            _cycle.WaveEnded += wave => _ended.Add(wave);
            _cycle.PhaseChanged += phase => _phases.Add(phase);
        }

        private void Resolve(int count)
        {
            for (var i = 0; i < count; i++)
                _cycle.NotifyEnemyResolved();
        }

        [Test]
        public void Starts_Build_Wave1_Timer20()
        {
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(_cycle.Wave, Is.EqualTo(1));
            Assert.That(_cycle.BuildTimeLeft, Is.EqualTo(20f));
        }

        [Test]
        public void BuildTimerExpires_StartsAttack()
        {
            var started = 0;
            _cycle.WaveStarted += wave => started = wave;

            _cycle.Tick(19.5f);
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(_cycle.BuildTimeLeft, Is.EqualTo(0.5f).Within(1e-4f));

            _cycle.Tick(0.5f);
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Attack));
            Assert.That(_cycle.BuildTimeLeft, Is.Zero);
            Assert.That(started, Is.EqualTo(1));
        }

        [Test]
        public void StartWaveNow_InBuild_StartsAttack()
        {
            _cycle.StartWaveNow();

            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Attack));
        }

        [Test]
        public void StartWaveNow_InAttack_Ignored()
        {
            _cycle.StartWaveNow();
            _cycle.StartWaveNow();

            Assert.That(_phases, Is.EqualTo(new[] { WavePhase.Attack }));
            Assert.That(_spawned, Is.EqualTo(1));
        }

        [Test]
        public void Attack_FirstSpawnAtOnce_ThenEvery0_8s()
        {
            _cycle.StartWaveNow();
            Assert.That(_spawned, Is.EqualTo(1));

            _cycle.Tick(0.7f);
            Assert.That(_spawned, Is.EqualTo(1));

            _cycle.Tick(0.1f);
            Assert.That(_spawned, Is.EqualTo(2));
        }

        [Test]
        public void Attack_SpawnsExactlyPlannedCount()
        {
            _cycle.StartWaveNow();
            for (var i = 0; i < 1000; i++)
                _cycle.Tick(0.1f);

            Assert.That(_spawned, Is.EqualTo(10));
        }

        [Test]
        public void LargeDt_SpawnsCatchUp()
        {
            _cycle.StartWaveNow();
            _cycle.Tick(2.4f);

            Assert.That(_spawned, Is.EqualTo(4));
        }

        [Test]
        public void NotEndedUntilAllSpawnedAndResolved()
        {
            _cycle.StartWaveNow();
            Resolve(1);
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Attack), "Поле порожнє, але вийшли ще не всі");

            _cycle.Tick(100f);
            Resolve(8);
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Attack));

            Resolve(1);
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Build));
        }

        [Test]
        public void AllResolved_Bonus25_NextBuildWave2_WaveEndedOnce()
        {
            _cycle.StartWaveNow();
            _cycle.Tick(100f);
            Resolve(10);

            Assert.That(_wallet.Gold, Is.EqualTo(StartGold + 25));
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(_cycle.Wave, Is.EqualTo(2));
            Assert.That(_cycle.BuildTimeLeft, Is.EqualTo(20f));
            Assert.That(_ended, Is.EqualTo(new[] { 1 }));

            _cycle.StartWaveNow();
            _cycle.Tick(100f);
            Assert.That(_spawned, Is.EqualTo(10 + 14));
        }

        [Test]
        public void LastEnemyReachesCore_WaveStillEnds()
        {
            _cycle.StartWaveNow();
            _cycle.Tick(100f);
            Resolve(9);

            _lives.Lose(1);
            Resolve(1);

            Assert.That(_cycle.Wave, Is.EqualTo(2));
            Assert.That(_wallet.Gold, Is.EqualTo(StartGold + 25));
        }

        [Test]
        public void LivesDepleted_DefeatOnce_NoBonus_NoMoreSpawns()
        {
            _cycle.StartWaveNow();
            _cycle.Tick(0.8f);

            _lives.Lose(20);
            Resolve(2);
            _cycle.Tick(100f);
            _cycle.StartWaveNow();

            Assert.That(_phases, Is.EqualTo(new[] { WavePhase.Attack, WavePhase.Defeat }));
            Assert.That(_spawned, Is.EqualTo(2));
            Assert.That(_wallet.Gold, Is.EqualTo(StartGold));
            Assert.That(_ended, Is.Empty);
        }

        [Test]
        public void LastEnemyTakesLastLife_DefeatNotVictory()
        {
            Create(new WaveRules(totalWaves: 1));
            _cycle.StartWaveNow();
            _cycle.Tick(100f);
            Resolve(9);

            _lives.Lose(20);
            Resolve(1);

            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Defeat));
            Assert.That(_wallet.Gold, Is.EqualTo(StartGold));
        }

        [Test]
        public void Wave15Resolved_Victory()
        {
            for (var wave = 1; wave <= 15; wave++)
            {
                Assert.That(_cycle.Wave, Is.EqualTo(wave));
                var before = _spawned;
                _cycle.StartWaveNow();
                _cycle.Tick(100f);
                Resolve(_spawned - before);
            }

            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Victory));
            Assert.That(_wallet.Gold, Is.EqualTo(StartGold + 15 * 25));
            Assert.That(_ended, Is.EqualTo(Enumerable.Range(1, 15)));

            _lives.Lose(20);
            Assert.That(_cycle.Phase, Is.EqualTo(WavePhase.Victory), "Після перемоги поразки бути не може");
        }

        [Test]
        public void Group_ComesOutTightly_ThenUsualPause()
        {
            CreateWithGroups();
            _cycle.StartWaveNow();
            _cycle.Tick(0.3f);
            Assert.That(_spawned, Is.EqualTo(3));

            _cycle.Tick(0.1f);
            Assert.That(_spawned, Is.EqualTo(3), "Між групами звичайна пауза");
            _cycle.Tick(0.7f);
            Assert.That(_spawned, Is.EqualTo(4));
        }

        [Test]
        public void LivesDepletedMidGroup_NoMoreSpawns_OneDefeat()
        {
            CreateWithGroups();
            _cycle.StartWaveNow();
            _cycle.Tick(0.15f);
            Assert.That(_spawned, Is.EqualTo(2));

            _lives.Lose(20);
            _cycle.Tick(100f);

            Assert.That(_spawned, Is.EqualTo(2));
            Assert.That(_phases, Is.EqualTo(new[] { WavePhase.Attack, WavePhase.Defeat }));
            Assert.That(_wallet.Gold, Is.EqualTo(StartGold));
        }

        [Test]
        public void EnemiesLeft_CountsThoseNotYetSpawned()
        {
            _cycle.StartWaveNow();
            Assert.That(_cycle.EnemiesLeft, Is.EqualTo(10));

            _cycle.Tick(0.8f);
            Assert.That(_cycle.EnemiesLeft, Is.EqualTo(10), "Вихід на поле нічого не зменшує");

            Resolve(2);
            Assert.That(_cycle.EnemiesLeft, Is.EqualTo(8));
        }

        [Test]
        public void ResolvedMoreThanSpawned_Throws()
        {
            _cycle.StartWaveNow();
            Resolve(1);

            Assert.Throws<InvalidOperationException>(() => _cycle.NotifyEnemyResolved());
        }
    }
}
