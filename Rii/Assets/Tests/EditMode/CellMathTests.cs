using NUnit.Framework;
using Rii.Grid;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class CellMathTests
    {
        [TestCase(0f, 0f, 0, 0)]
        [TestCase(0.49f, -0.49f, 0, 0)]
        [TestCase(0.5f, 0.5f, 1, 1)]
        [TestCase(1.5f, 2.5f, 2, 3)]
        [TestCase(-0.51f, 4f, -1, 4)]
        [TestCase(15.2f, 8.4f, 15, 8)]
        public void CellAt_RoundsToNearestCenter(float x, float y, int cellX, int cellY)
        {
            Assert.That(CellMath.CellAt(new Vector2(x, y)), Is.EqualTo(new Vector2Int(cellX, cellY)));
        }

        [Test]
        public void CellCenter_MatchesCellCoordinates()
        {
            Assert.That(CellMath.CellCenter(new Vector2Int(7, 3)), Is.EqualTo(new Vector2(7f, 3f)));
        }

        [Test]
        public void CellAt_OfCellCenter_ReturnsSameCell()
        {
            var cell = new Vector2Int(12, 6);

            Assert.That(CellMath.CellAt(CellMath.CellCenter(cell)), Is.EqualTo(cell));
        }
    }
}
