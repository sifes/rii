using NUnit.Framework;
using Rii.Game.Config;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class EnemyConfigTests
    {
        private EnemyConfig _enemy;

        [SetUp]
        public void SetUp() => _enemy = ScriptableObject.CreateInstance<EnemyConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_enemy);

        [Test]
        public void Defaults_MatchGddBit()
        {
            Assert.That(_enemy.Health, Is.EqualTo(30f));
            Assert.That(_enemy.Speed, Is.EqualTo(2f));
            Assert.That(_enemy.Reward, Is.EqualTo(5));
            Assert.That(_enemy.BudgetCost, Is.EqualTo(10));
            Assert.That(_enemy.DangerWeight, Is.EqualTo(1f));
            Assert.That(_enemy.CoreDamage, Is.EqualTo(1));
        }
    }
}
