using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Rii.Navigation
{
    /// <summary>Чим маршрут Рою відрізняється від найкоротшого.</summary>
    public enum RouteTrend
    {
        Shortest,
        North,
        South,

        /// <summary>Маршрут інший, але в середньому не вищий і не нижчий за найкоротший.</summary>
        Detour,
    }

    public static class RouteTrends
    {
        public static RouteTrend Describe(IReadOnlyList<Vector2Int> route, IReadOnlyList<Vector2Int> shortest)
        {
            if (route == null)
                throw new ArgumentNullException(nameof(route));
            if (shortest == null)
                throw new ArgumentNullException(nameof(shortest));
            if (route.Count == 0 || shortest.Count == 0)
                throw new ArgumentException("Маршрут порожній");
            if (route.SequenceEqual(shortest))
                return RouteTrend.Shortest;

            // Порівнюємо середні рядки в цілих числах, щоб рівність була точною.
            var difference = route.Sum(cell => cell.y) * shortest.Count - shortest.Sum(cell => cell.y) * route.Count;
            if (difference == 0)
                return RouteTrend.Detour;
            return difference > 0 ? RouteTrend.North : RouteTrend.South;
        }
    }
}
