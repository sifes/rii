using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Grid;
using Rii.Navigation;
using UnityEngine;

namespace Rii.Tests.EditMode
{
    /// <summary>Маршрути за характером ворога (GDD: «Навігатор»).</summary>
    public sealed class NavigatorTests
    {
        private GridMap _grid;
        private Navigator _navigator;

        [SetUp]
        public void CreateNavigator()
        {
            _grid = new GridMap(16, 9, new Vector2Int(0, 4), new Vector2Int(15, 4));
            _navigator = new Navigator(_grid);
        }

        [Test]
        public void NoDanger_EveryoneGoesShortest()
        {
            Assert.That(_navigator.FindPathFromEntrance(1f), Is.EqualTo(_navigator.FindPathFromEntrance(0f)));
            Assert.That(_navigator.FindPathFromEntrance(1f), Has.Count.EqualTo(16));
        }

        [Test]
        public void DangerousRow_CautiousDetours_BoldGoesStraight()
        {
            for (var x = 3; x <= 12; x++)
                _navigator.Danger.Record(new Vector2Int(x, 4), 50f);
            _navigator.Danger.EndWave();

            var bit = _navigator.FindPathFromEntrance(1f);
            var jumper = _navigator.FindPathFromEntrance(0f);

            Assert.That(bit.Any(cell => cell.x >= 3 && cell.x <= 12 && cell.y == 4), Is.False);
            Assert.That(jumper.All(cell => cell.y == 4), Is.True);
        }

        [Test]
        public void SmallDanger_OnlyVeryCautiousDetours()
        {
            // Об'їзд однієї клітинки коштує два зайві кроки — 20. Для Щита небезпека 50 важить 15, для Біта — 50.
            _navigator.Danger.Record(new Vector2Int(7, 4), 50f);
            _navigator.Danger.Record(new Vector2Int(7, 8), 100f);
            _navigator.Danger.EndWave();

            Assert.That(_navigator.FindPathFromEntrance(1f), Has.Count.EqualTo(18));
            Assert.That(_navigator.FindPathFromEntrance(0.3f), Has.Count.EqualTo(16));
        }

        [Test]
        public void ClosedField_NoPath()
        {
            for (var y = 0; y < 9; y++)
                _grid.SetBlocked(new Vector2Int(7, y), true);

            Assert.That(_navigator.FindPathFromEntrance(1f), Is.Null);
        }

        [Test]
        public void NegativeCaution_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => _navigator.FindPathFromEntrance(-0.1f));

        [Test]
        public void Trend_ComparesWithShortest()
        {
            var straight = Row(4, 4, 4, 4);

            Assert.That(RouteTrends.Describe(Row(4, 4, 4, 4), straight), Is.EqualTo(RouteTrend.Shortest));
            Assert.That(RouteTrends.Describe(Row(4, 5, 5, 4), straight), Is.EqualTo(RouteTrend.North));
            Assert.That(RouteTrends.Describe(Row(4, 3, 4, 4), straight), Is.EqualTo(RouteTrend.South));
            Assert.That(RouteTrends.Describe(Row(4, 5, 3, 4), straight), Is.EqualTo(RouteTrend.Detour));
        }

        private static List<Vector2Int> Row(params int[] rows) =>
            rows.Select((y, x) => new Vector2Int(x, y)).ToList();
    }
}
