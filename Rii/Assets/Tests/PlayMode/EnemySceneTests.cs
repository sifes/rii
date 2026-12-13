using System.Collections;
using NUnit.Framework;
using Rii.Game.Enemies;
using Rii.Grid;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Сценарій T2 з GDD: ворог іде маршрутом і обходить нові вежі.</summary>
    public sealed class EnemySceneTests : Level1TestBase
    {
        private const float Step = 0.02f;
        private const int MaxSteps = 5000;

        [Test]
        public void T2_BitReachesCore_TakesOneLifeAndDisappears()
        {
            var bit = _session.SpawnTestBit();
            Assert.That(bit.Position, Is.EqualTo((Vector2)_session.Grid.Entrance));

            var steps = WalkToCore(bit);

            Assert.That(_session.Lives.Current, Is.EqualTo(19));
            Assert.That(_session.Enemies.Alive, Is.Empty);
            // 15 клітинок зі швидкістю 2 клітинки/с — 7,5 с.
            Assert.That(steps * Step, Is.EqualTo(7.5f).Within(0.05f));
        }

        [Test]
        public void T2_TowerAhead_BitGoesAroundSmoothly()
        {
            var bit = _session.SpawnTestBit();
            WalkUntilX(bit, 3.5f);

            var before = bit.Position;
            Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(6, 4)), Is.True);
            Assert.That(bit.Position, Is.EqualTo(before), "Перебудова маршруту не має зсувати ворога");

            WalkToCore(bit);

            Assert.That(_session.Lives.Current, Is.EqualTo(19));
        }

        [Test]
        public void CellsUnderBit_AreRefusedAndGoldKept()
        {
            var bit = _session.SpawnTestBit();
            WalkUntilX(bit, 3.5f);

            foreach (var cell in new[] { new Vector2Int(3, 4), new Vector2Int(4, 4) })
            {
                Assert.That(_session.TowerBuilder.Check(cell), Is.EqualTo(PlacementResult.EnemyOnCell));
                Assert.That(_session.TowerBuilder.TryPlace(cell), Is.False);
            }
            Assert.That(_session.Wallet.Gold, Is.EqualTo(300));
        }

        [Test]
        public void TwoBits_EachTakesLife()
        {
            var first = _session.SpawnTestBit();
            WalkUntilX(first, 2f);
            var second = _session.SpawnTestBit();

            WalkToCore(first);
            Assert.That(_session.Enemies.Alive, Is.EqualTo(new[] { second }));

            WalkToCore(second);
            Assert.That(_session.Lives.Current, Is.EqualTo(18));
        }

        [UnityTest]
        public IEnumerator Bit_MovesByItselfAndIsDestroyedAtCore()
        {
            var bit = _session.SpawnTestBit();
            yield return new WaitForSeconds(0.5f);
            Assert.That(bit.Position.x, Is.GreaterThan(0.5f));

            WalkToCore(bit);
            yield return null;
            Assert.That(bit == null, Is.True, "Об'єкт ворога має зникнути зі сцени");
        }

        [UnityTest]
        public IEnumerator Snapshot_BitDetour_SavedToLogs()
        {
            var bit = _session.SpawnTestBit();
            WalkUntilX(bit, 3.5f);
            _session.TowerBuilder.TryPlace(new Vector2Int(6, 4));
            WalkUntilX(bit, 5f);
            _session.SpawnTestBit();

            yield return SaveSnapshot("level1-enemies.png");
        }

        private void WalkUntilX(Enemy enemy, float x)
        {
            for (var i = 0; i < MaxSteps && enemy.Position.x < x; i++)
                enemy.Tick(Step);
            Assert.That(enemy.Position.x, Is.GreaterThanOrEqualTo(x), "Ворог застряг");
        }

        /// <summary>Доводить ворога до Ядра й перевіряє кожен крок. Повертає кількість кроків.</summary>
        private int WalkToCore(Enemy enemy)
        {
            var reached = false;
            enemy.ReachedCore += _ => reached = true;

            var steps = 0;
            while (!reached && steps < MaxSteps)
            {
                var previous = enemy.Position;
                enemy.Tick(Step);
                steps++;

                var moved = enemy.Position - previous;
                Assert.That(moved.magnitude, Is.LessThanOrEqualTo(enemy.Config.Speed * Step + 1e-3f), "Ворог стрибнув");
                Assert.That(moved.x, Is.GreaterThanOrEqualTo(-1e-3f), "Ворог смикнувся назад");
                Assert.That(_session.Grid.IsBlocked(enemy.CurrentCell), Is.False, "Ворог зайшов у вежу");
                Assert.That(_session.Grid.IsBlocked(enemy.NextCell), Is.False, "Ворог іде у вежу");
            }

            Assert.That(reached, Is.True, "Ворог застряг");
            return steps;
        }
    }
}
