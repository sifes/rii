using System.Collections;
using NUnit.Framework;
using Rii.Game.Enemies;
using Rii.Game.Towers;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Лаг сповільнює всіх у дальності (GDD: «Вежі»).</summary>
    public sealed class LagTests : Level1TestBase
    {
        private const float Step = 0.02f;

        protected override TowerKind? InitialTower => TowerKind.Lag;

        [Test]
        public void SlowsEveryoneInRange()
        {
            var tower = PlaceLag(4);
            var first = BitAt(5f);
            var second = BitAt(3f);
            var outside = BitAt(1f);

            tower.Tick(Step);

            Assert.That(first.IsSlowed, Is.True);
            Assert.That(second.IsSlowed, Is.True);
            Assert.That(outside.IsSlowed, Is.False);
            Assert.That(first.HpBar.Fraction, Is.EqualTo(1f), "Лаг не завдає шкоди");

            // Біт іде 2 клітинки за секунду, сповільнений — одну.
            foreach (var bit in new[] { first, second, outside })
                bit.Tick(1f);
            Assert.That(first.Position.x, Is.EqualTo(6f).Within(1e-3f));
            Assert.That(second.Position.x, Is.EqualTo(4f).Within(1e-3f));
            Assert.That(outside.Position.x, Is.EqualTo(3f).Within(1e-3f));
        }

        [Test]
        public void SlowEnds_AfterSecondAndHalf()
        {
            var tower = PlaceLag(4);
            var bit = BitAt(5f);
            tower.Tick(Step);

            bit.Tick(1.5f);
            Assert.That(bit.Position.x, Is.EqualTo(6.5f).Within(1e-3f));
            Assert.That(bit.IsSlowed, Is.False);

            bit.Tick(1f);
            Assert.That(bit.Position.x, Is.EqualTo(8.5f).Within(1e-3f));
        }

        [Test]
        public void TwoLags_DoNotStack()
        {
            _session.Wallet.Add(100);
            var left = PlaceLag(4);
            var right = PlaceLag(6);
            var bit = BitAt(5f);

            left.Tick(Step);
            right.Tick(Step);
            bit.Tick(1f);

            Assert.That(bit.Position.x, Is.EqualTo(6f).Within(1e-3f));
        }

        [Test]
        public void NoTargets_DoesNotFire()
        {
            var tower = PlaceLag(4);
            for (var i = 0; i < 100; i++)
                tower.Tick(Step);
            Assert.That(tower.IsPulseVisible, Is.False);

            // Заряд не згорів: перший, хто зайшов, сповільнюється одразу.
            var bit = BitAt(4f);
            tower.Tick(Step);

            Assert.That(bit.IsSlowed, Is.True);
            Assert.That(tower.IsPulseVisible, Is.True);
        }

        [UnityTest]
        public IEnumerator Snapshot_LagAndMiner_SavedToLogs()
        {
            _session.Wallet.Add(500);
            var lag = PlaceLag(4);
            SelectTower(TowerKind.Miner);
            var minerCell = new Vector2Int(8, 5);
            _session.TowerBuilder.TryPlace(minerCell);
            _session.TowerBuilder.TryPlace(new Vector2Int(10, 5));
            foreach (var x in new[] { 1f, 2.5f, 4f, 5.5f })
                BitAt(x);

            Time.timeScale = 0f;
            try
            {
                lag.Tick(Step);
                _session.TowerBuilder.TryGetTower(minerCell, out var miner);
                miner.Tick(5f);
                yield return SaveSnapshot("level1-lag-miner.png");
            }
            finally
            {
                Time.timeScale = 1f;
            }
        }

        private LagTower PlaceLag(int x)
        {
            var cell = new Vector2Int(x, 3);
            Assert.That(_session.TowerBuilder.TryPlace(cell), Is.True);
            Assert.That(_session.TowerBuilder.TryGetTower(cell, out var tower), Is.True);
            return (LagTower)tower;
        }
    }
}
