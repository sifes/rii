using NUnit.Framework;
using Rii.Grid;
using UnityEngine;

namespace Rii.Tests.EditMode
{
    public sealed class PlacementRulesTests
    {
        private static readonly Vector2Int Entrance = new Vector2Int(0, 4);
        private static readonly Vector2Int Core = new Vector2Int(15, 4);

        private GridMap _grid;

        [SetUp]
        public void CreateGrid()
        {
            _grid = new GridMap(16, 9, Entrance, Core);
        }

        private void Block(int x, int y) => _grid.SetBlocked(new Vector2Int(x, y), true);

        private PlacementResult Check(int x, int y, params Vector2Int[] enemies) =>
            PlacementRules.Check(_grid, new Vector2Int(x, y), enemies);

        [Test]
        public void FreeCell_Ok() => Assert.That(Check(5, 5), Is.EqualTo(PlacementResult.Ok));

        [Test]
        public void Entrance_Reserved() => Assert.That(Check(0, 4), Is.EqualTo(PlacementResult.Reserved));

        [Test]
        public void Core_Reserved() => Assert.That(Check(15, 4), Is.EqualTo(PlacementResult.Reserved));

        [TestCase(-1, 4)]
        [TestCase(16, 4)]
        [TestCase(3, 9)]
        public void Outside_OutOfBounds(int x, int y) =>
            Assert.That(Check(x, y), Is.EqualTo(PlacementResult.OutOfBounds));

        [Test]
        public void TowerCell_Occupied()
        {
            Block(5, 5);
            Assert.That(Check(5, 5), Is.EqualTo(PlacementResult.Occupied));
        }

        [Test]
        public void LastGapInWall_BlocksPath()
        {
            for (var y = 0; y <= 7; y++)
                Block(7, y);

            Assert.That(Check(7, 8), Is.EqualTo(PlacementResult.BlocksPath));
        }

        [Test]
        public void ClosingEntrance_BlocksPath()
        {
            Block(1, 4);
            Block(0, 3);

            Assert.That(Check(0, 5), Is.EqualTo(PlacementResult.BlocksPath));
        }

        [Test]
        public void Check_NeverChangesGrid()
        {
            for (var y = 0; y <= 7; y++)
                Block(7, y);

            Check(7, 8);
            Check(3, 3);

            Assert.That(_grid.IsBlocked(new Vector2Int(7, 8)), Is.False);
            Assert.That(_grid.IsBlocked(new Vector2Int(3, 3)), Is.False);
        }

        [Test]
        public void CellUnderEnemy_EnemyOnCell()
        {
            Assert.That(Check(6, 4, new Vector2Int(6, 4)), Is.EqualTo(PlacementResult.EnemyOnCell));
        }

        [Test]
        public void EnclosesEnemy_BlocksPath()
        {
            Block(2, 0);
            Block(4, 0);

            Assert.That(Check(3, 1, new Vector2Int(3, 0)), Is.EqualTo(PlacementResult.BlocksPath));
        }

        [Test]
        public void EnemyElsewhere_Ok()
        {
            Assert.That(Check(3, 1, new Vector2Int(10, 4)), Is.EqualTo(PlacementResult.Ok));
        }
    }
}
