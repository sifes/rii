using System;
using NUnit.Framework;
using Rii.Combat;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class RouteFollowerTests
    {
        private RouteFollower _follower;

        [SetUp]
        public void SetUp() => _follower = new RouteFollower(new[] { Cell(0, 4), Cell(1, 4), Cell(2, 4) });

        private static Vector2Int Cell(int x, int y) => new Vector2Int(x, y);

        private void AssertPosition(float x, float y)
        {
            Assert.That(_follower.Position.x, Is.EqualTo(x).Within(1e-4f));
            Assert.That(_follower.Position.y, Is.EqualTo(y).Within(1e-4f));
        }

        [Test]
        public void New_StandsOnFirstCell()
        {
            AssertPosition(0f, 4f);
            Assert.That(_follower.CurrentCell, Is.EqualTo(Cell(0, 4)));
            Assert.That(_follower.NextCell, Is.EqualTo(Cell(1, 4)));
            Assert.That(_follower.ReachedEnd, Is.False);
        }

        [Test]
        public void Advance_Half_BetweenFirstCells()
        {
            _follower.Advance(0.5f);

            AssertPosition(0.5f, 4f);
            Assert.That(_follower.CurrentCell, Is.EqualTo(Cell(0, 4)));
            Assert.That(_follower.NextCell, Is.EqualTo(Cell(1, 4)));
        }

        [Test]
        public void Advance_OverSeveralCells_OneCall()
        {
            _follower.Advance(1.25f);

            AssertPosition(1.25f, 4f);
            Assert.That(_follower.CurrentCell, Is.EqualTo(Cell(1, 4)));
            Assert.That(_follower.NextCell, Is.EqualTo(Cell(2, 4)));
        }

        [Test]
        public void Advance_PastEnd_ReachedEndAtLastCell()
        {
            _follower.Advance(10f);

            Assert.That(_follower.ReachedEnd, Is.True);
            AssertPosition(2f, 4f);
            Assert.That(_follower.NextCell, Is.EqualTo(Cell(2, 4)));
            Assert.That(_follower.RemainingPathLength, Is.Zero);
        }

        [Test]
        public void RemainingPathLength_Decreases()
        {
            Assert.That(_follower.RemainingPathLength, Is.EqualTo(2f).Within(1e-4f));

            _follower.Advance(0.5f);

            Assert.That(_follower.RemainingPathLength, Is.EqualTo(1.5f).Within(1e-4f));
        }

        [Test]
        public void Reroute_GoesToNextCellThenNewPath()
        {
            _follower.Advance(0.5f);
            _follower.Reroute(new[] { Cell(1, 4), Cell(1, 5), Cell(2, 5) });

            // Сама зміна маршруту нікуди не переносить.
            AssertPosition(0.5f, 4f);

            _follower.Advance(0.5f);
            AssertPosition(1f, 4f);

            _follower.Advance(0.5f);
            AssertPosition(1f, 4.5f);

            _follower.Advance(1.5f);
            AssertPosition(2f, 5f);
            Assert.That(_follower.ReachedEnd, Is.True);
        }

        [Test]
        public void Reroute_WrongStart_Throws()
        {
            _follower.Advance(0.5f);

            Assert.Throws<ArgumentException>(() => _follower.Reroute(new[] { Cell(0, 4), Cell(0, 5) }));
            Assert.Throws<ArgumentException>(() => _follower.Reroute(Array.Empty<Vector2Int>()));
        }

        [Test]
        public void InvalidInput_Throws()
        {
            Assert.Throws<ArgumentException>(() => new RouteFollower(Array.Empty<Vector2Int>()));
            Assert.Throws<ArgumentOutOfRangeException>(() => _follower.Advance(-0.1f));
        }
    }
}
