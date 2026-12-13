using System;
using System.Linq;
using NUnit.Framework;
using Rii.Grid;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class GridMapTests
    {
        private static GridMap Level1() => new GridMap(16, 9, new Vector2Int(0, 4), new Vector2Int(15, 4));

        [Test]
        public void New_Level1Values_Is16x9WithEntranceAndCore()
        {
            var grid = Level1();

            Assert.That(grid.Width, Is.EqualTo(16));
            Assert.That(grid.Height, Is.EqualTo(9));
            Assert.That(grid.Entrance, Is.EqualTo(new Vector2Int(0, 4)));
            Assert.That(grid.Core, Is.EqualTo(new Vector2Int(15, 4)));
        }

        [TestCase(-1, 0, false)]
        [TestCase(16, 0, false)]
        [TestCase(0, 9, false)]
        [TestCase(0, -1, false)]
        [TestCase(0, 0, true)]
        [TestCase(15, 8, true)]
        public void IsInside_Bounds(int x, int y, bool expected)
        {
            Assert.That(Level1().IsInside(new Vector2Int(x, y)), Is.EqualTo(expected));
        }

        [Test]
        public void IsReserved_EntranceAndCore_True()
        {
            var grid = Level1();

            Assert.That(grid.IsReserved(new Vector2Int(0, 4)), Is.True);
            Assert.That(grid.IsReserved(new Vector2Int(15, 4)), Is.True);
            Assert.That(grid.IsReserved(new Vector2Int(1, 4)), Is.False);
        }

        [Test]
        public void SetBlocked_TogglesWalkable()
        {
            var grid = Level1();
            var cell = new Vector2Int(5, 5);

            grid.SetBlocked(cell, true);
            Assert.That(grid.IsBlocked(cell), Is.True);
            Assert.That(grid.IsWalkable(cell), Is.False);

            grid.SetBlocked(cell, false);
            Assert.That(grid.IsBlocked(cell), Is.False);
            Assert.That(grid.IsWalkable(cell), Is.True);
        }

        [Test]
        public void SetBlocked_Reserved_Throws()
        {
            Assert.Throws<InvalidOperationException>(() => Level1().SetBlocked(new Vector2Int(0, 4), true));
        }

        [Test]
        public void SetBlocked_Outside_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Level1().SetBlocked(new Vector2Int(16, 0), true));
        }

        [Test]
        public void Outside_IsNotWalkableAndNotBlocked()
        {
            var grid = Level1();
            var outside = new Vector2Int(-1, 4);

            Assert.That(grid.IsWalkable(outside), Is.False);
            Assert.That(grid.IsBlocked(outside), Is.False);
        }

        [Test]
        public void Neighbours_Corner_ReturnsTwo()
        {
            var neighbours = Level1().Neighbours(new Vector2Int(0, 0)).ToList();

            Assert.That(neighbours, Is.EquivalentTo(new[] { new Vector2Int(1, 0), new Vector2Int(0, 1) }));
        }

        [Test]
        public void Neighbours_Middle_FourInFixedOrder()
        {
            var neighbours = Level1().Neighbours(new Vector2Int(5, 5)).ToList();

            Assert.That(neighbours, Is.EqualTo(new[]
            {
                new Vector2Int(6, 5), new Vector2Int(5, 6), new Vector2Int(4, 5), new Vector2Int(5, 4),
            }));
        }

        [Test]
        public void New_EntranceOutside_Throws()
        {
            Assert.Throws<ArgumentException>(() => new GridMap(16, 9, new Vector2Int(-1, 4), new Vector2Int(15, 4)));
        }

        [Test]
        public void New_EntranceEqualsCore_Throws()
        {
            Assert.Throws<ArgumentException>(() => new GridMap(16, 9, new Vector2Int(3, 3), new Vector2Int(3, 3)));
        }
    }
}
