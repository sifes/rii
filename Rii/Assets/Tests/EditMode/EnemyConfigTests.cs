using NUnit.Framework;
using Rii.Game.Config;
using Rii.Waves;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class EnemyConfigTests
    {
        private EnemyConfig _enemy;

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_enemy);

        // Назва, HP, швидкість, нагорода, ціна в бюджеті, α, група, життя — таблиця «Вороги» GDD.
        [TestCase(EnemyKind.Bit, "Біт", 30f, 2f, 5, 10, 0.5f, 1, 1)]
        [TestCase(EnemyKind.Jumper, "Стрибун", 20f, 3.5f, 6, 12, 0f, 1, 1)]
        [TestCase(EnemyKind.Shield, "Щит", 90f, 1.5f, 12, 30, 0.3f, 1, 1)]
        [TestCase(EnemyKind.Swarm, "Рійок", 8f, 2.5f, 2, 24, 0.5f, 8, 1)]
        [TestCase(EnemyKind.Boss, "Ядро-бос", 1500f, 1f, 100, 400, 0f, 1, 5)]
        public void CreateDefault_MatchesGdd(EnemyKind kind, string name, float health, float speed, int reward,
            int budgetCost, float dangerWeight, int groupSize, int coreDamage)
        {
            _enemy = EnemyConfig.CreateDefault(kind);

            Assert.That(_enemy.Kind, Is.EqualTo(kind));
            Assert.That(_enemy.DisplayName, Is.EqualTo(name));
            Assert.That(_enemy.Health, Is.EqualTo(health));
            Assert.That(_enemy.Speed, Is.EqualTo(speed));
            Assert.That(_enemy.Reward, Is.EqualTo(reward));
            Assert.That(_enemy.BudgetCost, Is.EqualTo(budgetCost));
            Assert.That(_enemy.DangerWeight, Is.EqualTo(dangerWeight));
            Assert.That(_enemy.GroupSize, Is.EqualTo(groupSize));
            Assert.That(_enemy.CoreDamage, Is.EqualTo(coreDamage));
        }

        [Test]
        public void Shield_ResistsLaserOnly()
        {
            _enemy = EnemyConfig.CreateDefault(EnemyKind.Shield);
            Assert.That(_enemy.DamageTaken(TowerKind.Laser), Is.EqualTo(0.3f).Within(1e-6f));
            Assert.That(_enemy.DamageTaken(TowerKind.Impulse), Is.EqualTo(1f));
        }

        [TestCase(EnemyKind.Bit)]
        [TestCase(EnemyKind.Jumper)]
        [TestCase(EnemyKind.Swarm)]
        [TestCase(EnemyKind.Boss)]
        public void Others_TakeFullDamage(EnemyKind kind)
        {
            _enemy = EnemyConfig.CreateDefault(kind);
            Assert.That(_enemy.DamageTaken(TowerKind.Laser), Is.EqualTo(1f));
            Assert.That(_enemy.DamageTaken(TowerKind.Impulse), Is.EqualTo(1f));
        }

        [Test]
        public void NewAsset_IsBit()
        {
            _enemy = ScriptableObject.CreateInstance<EnemyConfig>();
            Assert.That(_enemy.Kind, Is.EqualTo(EnemyKind.Bit));
            Assert.That(_enemy.Health, Is.EqualTo(30f));
        }
    }
}
