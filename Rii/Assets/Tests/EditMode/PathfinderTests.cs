using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Grid;
using Rii.Navigation;
using UnityEngine;

namespace Rii.Tests.EditMode
{
    public sealed class PathfinderTests
    {
        private static readonly Vector2Int Entrance = new Vector2Int(0, 4);
        private static readonly Vector2Int Core = new Vector2Int(15, 4);

        private static GridMap NewLevel1() => new GridMap(16, 9, Entrance, Core);

        private static void BuildWall(GridMap grid, int x, int fromY, int toY)
        {
            for (var y = fromY; y <= toY; y++)
                grid.SetBlocked(new Vector2Int(x, y), true);
        }

        [Test]
        public void EmptyField_FindsStraightPath()
        {
            var path = Pathfinder.FindPath(NewLevel1(), Entrance, Core);

            Assert.That(path, Has.Count.EqualTo(16));
            Assert.That(path.All(cell => cell.y == 4), Is.True);
            Assert.That(path.First(), Is.EqualTo(Entrance));
            Assert.That(path.Last(), Is.EqualTo(Core));
        }

        [Test]
        public void AvoidsTowers()
        {
            var grid = NewLevel1();
            BuildWall(grid, 7, 0, 7);

            var path = Pathfinder.FindPath(grid, Entrance, Core);

            Assert.That(path, Is.Not.Null);
            Assert.That(path, Does.Contain(new Vector2Int(7, 8)));
            Assert.That(path.Any(grid.IsBlocked), Is.False);
        }

        [Test]
        public void FullyBlocked_ReturnsNull()
        {
            var grid = NewLevel1();
            BuildWall(grid, 7, 0, 8);

            Assert.That(Pathfinder.FindPath(grid, Entrance, Core), Is.Null);
        }

        [Test]
        public void Path_IsFourConnected()
        {
            var grid = NewLevel1();
            BuildWall(grid, 4, 0, 6);
            BuildWall(grid, 9, 2, 8);

            var path = Pathfinder.FindPath(grid, Entrance, Core);

            Assert.That(path, Is.Not.Null);
            for (var i = 1; i < path.Count; i++)
            {
                var step = path[i] - path[i - 1];
                Assert.That(Mathf.Abs(step.x) + Mathf.Abs(step.y), Is.EqualTo(1), $"Крок {i}: {path[i - 1]} → {path[i]}");
            }
        }

        [Test]
        public void Path_IsShortest()
        {
            var grid = NewLevel1();
            BuildWall(grid, 7, 0, 7);

            var path = Pathfinder.FindPath(grid, Entrance, Core);

            // 15 кроків по горизонталі, 4 вгору до рядка 8 і 4 назад униз до рядка 4.
            Assert.That(path, Has.Count.EqualTo(15 + 4 + 4 + 1));
        }

        [Test]
        public void SameInput_SamePath()
        {
            var grid = NewLevel1();
            BuildWall(grid, 5, 2, 6);

            var first = Pathfinder.FindPath(grid, Entrance, Core);
            var second = Pathfinder.FindPath(grid, Entrance, Core);

            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void EnterCost_MakesRouteDetour()
        {
            var expensive = new HashSet<Vector2Int>();
            for (var x = 3; x <= 12; x++)
                expensive.Add(new Vector2Int(x, 4));

            var path = Pathfinder.FindPath(NewLevel1(), Entrance, Core,
                cell => expensive.Contains(cell) ? 1000f : Pathfinder.BaseStepCost);

            Assert.That(path, Is.Not.Null);
            Assert.That(path.Any(expensive.Contains), Is.False);
        }

        [Test]
        public void FromEqualsTo_SingleCell()
        {
            var path = Pathfinder.FindPath(NewLevel1(), Entrance, Entrance);

            Assert.That(path, Is.EqualTo(new List<Vector2Int> { Entrance }));
        }

        [Test]
        public void EnterCostBelowBase_Throws()
        {
            Assert.Throws<ArgumentException>(() =>
                Pathfinder.FindPath(NewLevel1(), Entrance, Core, cell => 5f));
        }

        [Test]
        public void FromOutside_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                Pathfinder.FindPath(NewLevel1(), new Vector2Int(-1, 4), Core));
        }

        [Test]
        public void FromMiddleOfField_FindsPath()
        {
            var path = Pathfinder.FindPath(NewLevel1(), new Vector2Int(8, 0), Core);

            Assert.That(path, Is.Not.Null);
            Assert.That(path, Has.Count.EqualTo(7 + 4 + 1));
        }
    }
}
