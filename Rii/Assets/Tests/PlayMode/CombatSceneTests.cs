using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Game.Enemies;
using Rii.Game.Towers;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Лазер стріляє, вороги гинуть, гравець отримує нагороду.</summary>
    public sealed class CombatSceneTests : Level1TestBase
    {
        private const float Step = 0.02f;
        private const int MaxSteps = 5000;

        private readonly List<EnemyDamage> _hits = new List<EnemyDamage>();
        private readonly List<string> _log = new List<string>();

        [SetUp]
        public void ClearRecords()
        {
            _hits.Clear();
            _log.Clear();
        }

        [Test]
        public void Laser_KillsBitInThreeShots_AndPaysReward()
        {
            Record();
            PlaceLaser(3, 3);
            _session.SpawnTestBit();

            RunUntilFieldIsEmpty();

            Assert.That(_hits.Select(hit => hit.Amount), Is.EqualTo(new[] { 10f, 10f, 10f }));
            Assert.That(_hits.All(hit => hit.Source == TowerKind.Laser), Is.True);
            Assert.That(_hits.All(hit => hit.Cell.y == 4), Is.True);
            Assert.That(_log, Is.EqualTo(new[] { "damage", "damage", "damage", "kill" }));
            Assert.That(_session.Wallet.Gold, Is.EqualTo(300 - 100 + 5));
            Assert.That(_session.Lives.Current, Is.EqualTo(20));
        }

        [Test]
        public void FourLasersSameFrame_OneKillAndOneReward()
        {
            Record();
            _session.Wallet.Add(100);
            PlaceLaser(1, 3);
            PlaceLaser(1, 5);
            PlaceLaser(2, 3);
            PlaceLaser(2, 5);
            _session.SpawnTestBit();

            // Усі чотири готові й дістають до входу: трьох пострілів досить, четвертий не має цілі.
            TickTowers(Step);

            Assert.That(_hits, Has.Count.EqualTo(3));
            Assert.That(_log.Count(entry => entry == "kill"), Is.EqualTo(1));
            Assert.That(_session.Wallet.Gold, Is.EqualTo(5));
            Assert.That(_session.Enemies.Alive, Is.Empty);
        }

        [Test]
        public void DeadBit_CannotReachCoreOrDieAgain()
        {
            Record();
            var bit = _session.SpawnTestBit();

            bit.TakeDamage(100f, TowerKind.Laser);
            bit.TakeDamage(100f, TowerKind.Laser);
            bit.Tick(100f);

            Assert.That(_log, Is.EqualTo(new[] { "damage", "kill" }));
            Assert.That(_hits[0].Amount, Is.EqualTo(30f));
            Assert.That(_session.Wallet.Gold, Is.EqualTo(305));
            Assert.That(_session.Lives.Current, Is.EqualTo(20));
        }

        [Test]
        public void Laser_ShootsLeader()
        {
            var tower = PlaceLaser(3, 3);
            var leader = _session.SpawnTestBit();
            leader.Tick(1.5f);
            var follower = _session.SpawnTestBit();
            follower.Tick(0.75f);

            tower.Tick(Step);

            Assert.That(leader.HpBar.Fraction, Is.EqualTo(2f / 3f).Within(1e-4f));
            Assert.That(follower.HpBar.Fraction, Is.EqualTo(1f));
        }

        [Test]
        public void Laser_OutOfRange_DoesNotShoot()
        {
            Record();
            var tower = PlaceLaser(10, 0);
            _session.SpawnTestBit();

            for (var i = 0; i < 100; i++)
                tower.Tick(Step);

            Assert.That(_hits, Is.Empty);
            Assert.That(tower.IsBeamVisible, Is.False);
        }

        [Test]
        public void Beam_IsVisibleShortly()
        {
            var tower = PlaceLaser(1, 3);
            _session.SpawnTestBit();

            tower.Tick(Step);
            Assert.That(tower.IsBeamVisible, Is.True);

            tower.Tick(LaserTower.BeamSeconds + Step);
            Assert.That(tower.IsBeamVisible, Is.False);
        }

        [Test]
        public void HoverTower_ShowsRange()
        {
            var cell = new Vector2Int(5, 2);
            PlaceLaser(cell.x, cell.y);

            _session.Highlighter.ShowAt(cell);
            _session.RangeIndicator.Refresh();
            Assert.That(_session.RangeIndicator.IsVisible, Is.True);
            Assert.That(_session.RangeIndicator.Radius, Is.EqualTo(3f));

            _session.Highlighter.ShowAt(new Vector2Int(6, 2));
            _session.RangeIndicator.Refresh();
            Assert.That(_session.RangeIndicator.IsVisible, Is.False);
        }

        [UnityTest]
        public IEnumerator Laser_KillsBitByItself()
        {
            PlaceLaser(3, 3);
            var bit = _session.SpawnTestBit();

            yield return new WaitForSeconds(2.5f);

            Assert.That(bit == null, Is.True, "Об'єкт ворога має зникнути зі сцени");
            Assert.That(_session.Wallet.Gold, Is.EqualTo(205));
        }

        [UnityTest]
        public IEnumerator Snapshot_Combat_SavedToLogs()
        {
            PlaceLaser(4, 3);
            var leader = _session.SpawnTestBit();
            leader.Tick(1.8f);
            _session.SpawnTestBit().Tick(1f);
            leader.TakeDamage(10f, TowerKind.Laser);

            _session.Highlighter.ShowAt(new Vector2Int(4, 3));
            _session.Highlighter.enabled = false;

            // Заморожуємо гру одразу після пострілу, щоб промінь лишився в кадрі.
            Time.timeScale = 0f;
            try
            {
                foreach (var tower in _session.TowerBuilder.Towers)
                    tower.Tick(Step);
                yield return SaveSnapshot("level1-combat.png");
            }
            finally
            {
                Time.timeScale = 1f;
            }
        }

        private void Record()
        {
            _session.Events.EnemyDamaged += hit =>
            {
                _hits.Add(hit);
                _log.Add("damage");
            };
            _session.Events.EnemyKilled += _ => _log.Add("kill");
        }

        private LaserTower PlaceLaser(int x, int y)
        {
            var cell = new Vector2Int(x, y);
            Assert.That(_session.TowerBuilder.TryPlace(cell), Is.True);
            Assert.That(_session.TowerBuilder.TryGetTower(cell, out var tower), Is.True);
            return tower;
        }

        private void TickTowers(float deltaTime)
        {
            foreach (var tower in _session.TowerBuilder.Towers)
                tower.Tick(deltaTime);
        }

        private void RunUntilFieldIsEmpty()
        {
            for (var i = 0; i < MaxSteps && _session.Enemies.Alive.Count > 0; i++)
            {
                foreach (var enemy in new List<Enemy>(_session.Enemies.Alive))
                    enemy.Tick(Step);
                TickTowers(Step);
            }
            Assert.That(_session.Enemies.Alive, Is.Empty, "Вороги не зникли");
        }
    }
}
