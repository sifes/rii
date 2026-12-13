using NUnit.Framework;
using Rii.Game.Config;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class TowerConfigTests
    {
        private TowerConfig _tower;

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_tower);

        // Назва, шкода, постріли за секунду, дальність, ціна — таблиця «Вежі» GDD.
        [TestCase(TowerKind.Laser, "Лазер", 10f, 2f, 3f, 100)]
        [TestCase(TowerKind.Impulse, "Імпульс", 8f, 0.5f, 2.5f, 150)]
        [TestCase(TowerKind.Lag, "Лаг", 0f, 0.5f, 2.5f, 120)]
        [TestCase(TowerKind.Miner, "Майнер", 0f, 0f, 0f, 150)]
        public void CreateDefault_MatchesGdd(TowerKind kind, string name, float damage, float rate, float range, int cost)
        {
            _tower = TowerConfig.CreateDefault(kind);

            Assert.That(_tower.Kind, Is.EqualTo(kind));
            Assert.That(_tower.DisplayName, Is.EqualTo(name));
            Assert.That(_tower.Damage, Is.EqualTo(damage));
            Assert.That(_tower.ShotsPerSecond, Is.EqualTo(rate));
            Assert.That(_tower.DamagePerSecond, Is.EqualTo(damage * rate));
            Assert.That(_tower.Range, Is.EqualTo(range));
            Assert.That(_tower.Cost, Is.EqualTo(cost));
        }

        [Test]
        public void Impulse_BlastRadius()
        {
            _tower = TowerConfig.CreateDefault(TowerKind.Impulse);
            Assert.That(_tower.BlastRadius, Is.EqualTo(1.5f));
        }

        [Test]
        public void Lag_HalvesSpeedForSecondAndHalf()
        {
            _tower = TowerConfig.CreateDefault(TowerKind.Lag);
            Assert.That(_tower.Slow, Is.EqualTo(0.5f));
            Assert.That(_tower.SlowSeconds, Is.EqualTo(1.5f));
        }

        [Test]
        public void Miner_Pays15Every5Seconds()
        {
            _tower = TowerConfig.CreateDefault(TowerKind.Miner);
            Assert.That(_tower.Income, Is.EqualTo(15));
            Assert.That(_tower.IncomeInterval, Is.EqualTo(5f));
        }

        [Test]
        public void NewAsset_IsLaser()
        {
            _tower = ScriptableObject.CreateInstance<TowerConfig>();
            Assert.That(_tower.Kind, Is.EqualTo(TowerKind.Laser));
            Assert.That(_tower.Cost, Is.EqualTo(100));
        }
    }
}
