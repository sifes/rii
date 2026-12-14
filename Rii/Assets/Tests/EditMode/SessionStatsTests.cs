using NUnit.Framework;
using Rii.Economy;
using Rii.Waves;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class SessionStatsTests
    {
        private GameEvents _events;
        private SessionStats _stats;

        [SetUp]
        public void SetUp()
        {
            _events = new GameEvents();
            _stats = new SessionStats(_events);
        }

        [Test]
        public void Kills_Counted()
        {
            _events.RaiseEnemyKilled(new EnemyDeath(EnemyKind.Bit, Vector2.zero));
            _events.RaiseEnemyKilled(new EnemyDeath(EnemyKind.Boss, Vector2.one));

            Assert.That(_stats.Kills, Is.EqualTo(2));
        }

        [Test]
        public void BestTower_ByDamage()
        {
            Damage(TowerKind.Laser, 10f);
            Damage(TowerKind.Impulse, 8f);
            Assert.That(_stats.BestTower, Is.EqualTo(TowerKind.Laser));

            Damage(TowerKind.Impulse, 8f);
            Assert.That(_stats.BestTower, Is.EqualTo(TowerKind.Impulse));
            Assert.That(_stats.DamageBy(TowerKind.Impulse), Is.EqualTo(16f));
            Assert.That(_stats.DamageBy(TowerKind.Laser), Is.EqualTo(10f));
        }

        [Test]
        public void EqualDamage_EarlierKind()
        {
            Damage(TowerKind.Impulse, 10f);
            Damage(TowerKind.Laser, 10f);

            Assert.That(_stats.BestTower, Is.EqualTo(TowerKind.Laser));
        }

        [Test]
        public void NoDamage_Null() => Assert.That(_stats.BestTower, Is.Null);

        private void Damage(TowerKind source, float amount) =>
            _events.RaiseEnemyDamaged(new EnemyDamage(Vector2Int.zero, source, amount));
    }
}
