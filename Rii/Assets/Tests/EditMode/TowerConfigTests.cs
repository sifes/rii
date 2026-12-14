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
            Assert.That(_tower.At(1).DamagePerSecond, Is.EqualTo(damage * rate));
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

        // GDD: «рівень 2 дає +40% до головного параметра, рівень 3 — ще +40%».
        [TestCase(TowerKind.Laser, 10f, 14f, 18f)]
        [TestCase(TowerKind.Impulse, 8f, 11.2f, 14.4f)]
        [TestCase(TowerKind.Lag, 0f, 0f, 0f)]
        public void At_DamageGrowsBy40PercentOfBase(TowerKind kind, float first, float second, float third)
        {
            _tower = TowerConfig.CreateDefault(kind);

            Assert.That(_tower.At(1).Damage, Is.EqualTo(first).Within(1e-4f));
            Assert.That(_tower.At(2).Damage, Is.EqualTo(second).Within(1e-4f));
            Assert.That(_tower.At(3).Damage, Is.EqualTo(third).Within(1e-4f));
        }

        [Test]
        public void At_LagSlowsStronger_NeverStops()
        {
            _tower = TowerConfig.CreateDefault(TowerKind.Lag);

            Assert.That(_tower.At(2).Slow, Is.EqualTo(0.7f).Within(1e-4f));
            Assert.That(_tower.At(3).Slow, Is.EqualTo(0.9f).Within(1e-4f));
        }

        [Test]
        public void At_MinerEarnsMore()
        {
            _tower = TowerConfig.CreateDefault(TowerKind.Miner);

            Assert.That(_tower.At(2).Income, Is.EqualTo(21));
            Assert.That(_tower.At(3).Income, Is.EqualTo(27));
        }

        [Test]
        public void At_UnknownLevel_Throws()
        {
            _tower = TowerConfig.CreateDefault(TowerKind.Laser);

            Assert.Throws<System.ArgumentOutOfRangeException>(() => _tower.At(0));
            Assert.Throws<System.ArgumentOutOfRangeException>(() => _tower.At(4));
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
