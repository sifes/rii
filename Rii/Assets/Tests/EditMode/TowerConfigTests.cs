using NUnit.Framework;
using Rii.Game.Config;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class TowerConfigTests
    {
        private TowerConfig _tower;

        [SetUp]
        public void SetUp() => _tower = ScriptableObject.CreateInstance<TowerConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_tower);

        [Test]
        public void Defaults_MatchGddLaser()
        {
            Assert.That(_tower.Kind, Is.EqualTo(TowerKind.Laser));
            Assert.That(_tower.Cost, Is.EqualTo(100));
            Assert.That(_tower.Damage, Is.EqualTo(10f));
            Assert.That(_tower.ShotsPerSecond, Is.EqualTo(2f));
            Assert.That(_tower.Range, Is.EqualTo(3f));
        }
    }
}
