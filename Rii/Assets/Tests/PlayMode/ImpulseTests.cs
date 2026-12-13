using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Rii.Game.Enemies;
using Rii.Game.Towers;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Імпульс б'є по площі навколо цілі (GDD: «Вежі»).</summary>
    public sealed class ImpulseTests : Level1TestBase
    {
        private const float Step = 0.02f;

        protected override TowerKind? InitialTower => TowerKind.Impulse;

        [Test]
        public void Blast_HitsAllWithinRadius_NotOutside()
        {
            var tower = PlaceImpulse();
            var leader = BitAt(5f);
            var inside = BitAt(3.6f);
            var outside = BitAt(3.4f);

            tower.Tick(Step);

            Assert.That(HealthOf(leader), Is.EqualTo(22f).Within(1e-3f));
            Assert.That(HealthOf(inside), Is.EqualTo(22f).Within(1e-3f));
            Assert.That(HealthOf(outside), Is.EqualTo(30f).Within(1e-3f));
        }

        [Test]
        public void Blast_KillsSeveral_RewardOncePerEnemy()
        {
            var kills = 0;
            var hits = new List<EnemyDamage>();
            _session.Events.EnemyKilled += _ => kills++;
            var tower = PlaceImpulse();
            foreach (var x in new[] { 5f, 4.5f, 4f })
                BitAt(x).TakeDamage(25f, TowerKind.Laser);
            _session.Events.EnemyDamaged += hits.Add;

            tower.Tick(Step);

            Assert.That(kills, Is.EqualTo(3));
            Assert.That(hits, Has.Count.EqualTo(3));
            Assert.That(hits, Has.All.Matches<EnemyDamage>(hit => hit.Source == TowerKind.Impulse && hit.Amount == 5f));
            Assert.That(_session.Wallet.Gold, Is.EqualTo(300 - 150 + 3 * 5));
            Assert.That(_session.Enemies.Alive, Is.Empty);
        }

        [Test]
        public void ShootsOnceInTwoSeconds()
        {
            var tower = PlaceImpulse();
            var bit = BitAt(5f);

            tower.Tick(Step);
            tower.Tick(1.9f);
            Assert.That(HealthOf(bit), Is.EqualTo(22f).Within(1e-3f));

            tower.Tick(0.1f);
            Assert.That(HealthOf(bit), Is.EqualTo(14f).Within(1e-3f));
        }

        [Test]
        public void TargetOutOfRange_DoesNotShoot()
        {
            var tower = PlaceImpulse();
            // До вежі 2,69 клітинки, хоча радіус вибуху дістав би ближче.
            var bit = BitAt(1.5f);

            tower.Tick(Step);

            Assert.That(HealthOf(bit), Is.EqualTo(30f));
            Assert.That(tower.IsBlastVisible, Is.False);
        }

        [Test]
        public void Blast_IsVisibleShortly()
        {
            var tower = PlaceImpulse();
            BitAt(5f);

            tower.Tick(Step);
            Assert.That(tower.IsBlastVisible, Is.True);

            tower.Tick(ImpulseTower.BlastSeconds + Step);
            Assert.That(tower.IsBlastVisible, Is.False);
        }

        [UnityTest]
        public IEnumerator Snapshot_Impulse_SavedToLogs()
        {
            var tower = PlaceImpulse();
            SelectTower(TowerKind.Laser);
            _session.TowerBuilder.TryPlace(new Vector2Int(6, 3));
            foreach (var x in new[] { 5f, 4.2f, 3.6f, 2.4f })
                BitAt(x);
            _session.Highlighter.ShowAt(new Vector2Int(4, 3));
            _session.Highlighter.enabled = false;

            Time.timeScale = 0f;
            try
            {
                tower.Tick(Step);
                yield return SaveSnapshot("level1-impulse.png");
            }
            finally
            {
                Time.timeScale = 1f;
            }
        }

        private ImpulseTower PlaceImpulse()
        {
            var cell = new Vector2Int(4, 3);
            Assert.That(_session.TowerBuilder.TryPlace(cell), Is.True);
            Assert.That(_session.TowerBuilder.TryGetTower(cell, out var tower), Is.True);
            return (ImpulseTower)tower;
        }

        /// <summary>Біт на прямому маршруті, за x клітинок від входу.</summary>
        private Enemy BitAt(float x)
        {
            var bit = SpawnBit();
            bit.Tick(x / bit.Config.Speed);
            Assert.That(bit.Position.x, Is.EqualTo(x).Within(1e-3f));
            return bit;
        }

        private static float HealthOf(Enemy enemy) => enemy.HpBar.Fraction * enemy.Config.Health;
    }
}
