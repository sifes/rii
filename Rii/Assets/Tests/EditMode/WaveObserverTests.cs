using System.Collections.Generic;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Economy;
using Rii.Waves;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class WaveObserverTests
    {
        private GameEvents _events;
        private CoreLives _lives;
        private WaveCycle _waves;
        private WaveObserver _observer;
        private WaveReport _report;
        private float _dps;

        private void Create(EnemyKind kind, int groupSize, float health)
        {
            // Усі хвилі з одного типу: перша — 100 бюджету, тобто одна група за 100.
            var rules = new WaveRules(budgetPerWave: 0);
            var prices = new Dictionary<EnemyKind, EnemyPrice>
            {
                [kind] = new EnemyPrice(100, groupSize, 0.1f),
                [EnemyKind.Bit] = new EnemyPrice(kind == EnemyKind.Bit ? 100 : 1000, groupSize, 0.1f),
            };
            _events = new GameEvents();
            _lives = new CoreLives(20);
            _waves = new WaveCycle(rules,
                new MixPlanner(rules, () => new WaveDemand(1f), prices, new[] { new MixShare(kind, 1, kind == EnemyKind.Bit ? 0 : 100) }, 0),
                new Wallet(0), _lives);
            _observer = new WaveObserver(_events, _lives, _waves, _ => health, () => _dps);
            _waves.WaveEnded += _ => _report = _observer.Report();
        }

        [Test]
        public void SwarmGroup_HealthIs64()
        {
            Create(EnemyKind.Swarm, 8, 8f);

            PassWave(seconds: 2f);

            Assert.That(_report.WaveHealth, Is.EqualTo(64f));
        }

        [Test]
        public void Margin_FromDpsAndAttackTime()
        {
            Create(EnemyKind.Bit, 2, 30f);
            _dps = 20f;
            _waves.Tick(10f);

            PassWave(seconds: 6f);

            Assert.That(_report.Duration, Is.EqualTo(6f).Within(1e-3f), "Будівництво до тривалості атаки не входить");
            Assert.That(_report.Margin, Is.EqualTo(20f * 6f / 60f).Within(1e-3f));
        }

        [Test]
        public void MainTower_AndItsShare()
        {
            Create(EnemyKind.Bit, 1, 30f);
            _waves.StartWaveNow();
            Damage(TowerKind.Laser, 64f);
            Damage(TowerKind.Impulse, 36f);
            _waves.NotifyEnemyResolved();

            Assert.That(_report.MainTower, Is.EqualTo(TowerKind.Laser));
            Assert.That(_report.MainTowerShare, Is.EqualTo(0.64f).Within(1e-4f));
        }

        [Test]
        public void NextWave_StartsFromZero()
        {
            Create(EnemyKind.Bit, 1, 30f);
            _waves.StartWaveNow();
            Damage(TowerKind.Laser, 100f);
            _lives.Lose(3);
            _waves.NotifyEnemyResolved();
            Assert.That(_report.LivesLost, Is.EqualTo(3));

            PassWave(seconds: 1f);

            Assert.That(_report.Wave, Is.EqualTo(2));
            Assert.That(_report.LivesLost, Is.Zero);
            Assert.That(_report.LivesLeft, Is.EqualTo(17));
            Assert.That(_report.MaxLives, Is.EqualTo(20));
            Assert.That(_report.WaveHealth, Is.EqualTo(30f));
            Assert.That(_report.MainTower, Is.Null);
            Assert.That(_report.MainTowerShare, Is.Zero);
            Assert.That(_report.Duration, Is.EqualTo(1f).Within(1e-3f));
        }

        private void PassWave(float seconds)
        {
            _waves.StartWaveNow();
            _waves.Tick(seconds);
            for (var left = _waves.EnemiesLeft; left > 0; left--)
                _waves.NotifyEnemyResolved();
        }

        private void Damage(TowerKind source, float amount) =>
            _events.RaiseEnemyDamaged(new EnemyDamage(Vector2Int.zero, source, amount));
    }
}
