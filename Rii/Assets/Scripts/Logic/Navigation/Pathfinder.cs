using System;
using System.Collections.Generic;
using Rii.Grid;
using UnityEngine;

namespace Rii.Navigation
{
    /// <summary>
    /// Пошук шляху A* по сітці з рухом у 4 напрямки (GDD: «Навігатор»).
    /// Результат детермінований: однакові вхідні дані завжди дають однаковий шлях.
    /// </summary>
    public static class Pathfinder
    {
        /// <summary>Вартість входу в клітинку без теплокарти.</summary>
        public const float BaseStepCost = 10f;

        /// <summary>
        /// Шукає найдешевший шлях від <paramref name="from"/> до <paramref name="to"/>.
        /// </summary>
        /// <param name="enterCost">
        /// Вартість входу в клітинку. Без неї кожен крок коштує <see cref="BaseStepCost"/>.
        /// Значення менше за базове заборонені: тоді евристика перестала б бути допустимою.
        /// </param>
        /// <returns>Клітинки шляху разом із початковою й кінцевою або null, якщо шляху немає.</returns>
        public static List<Vector2Int> FindPath(GridMap grid, Vector2Int from, Vector2Int to,
            Func<Vector2Int, float> enterCost = null)
        {
            if (grid == null)
                throw new ArgumentNullException(nameof(grid));
            if (!grid.IsInside(from))
                throw new ArgumentOutOfRangeException(nameof(from), from, "Початок поза полем");
            if (!grid.IsInside(to))
                throw new ArgumentOutOfRangeException(nameof(to), to, "Ціль поза полем");

            if (from == to)
                return new List<Vector2Int> { from };
            if (!grid.IsWalkable(to))
                return null;

            var count = grid.Width * grid.Height;
            var bestCost = new float[count];
            var cameFrom = new int[count];
            var closed = new bool[count];
            for (var i = 0; i < count; i++)
            {
                bestCost[i] = float.PositiveInfinity;
                cameFrom[i] = -1;
            }

            var open = new List<OpenEntry>();
            var sequence = 0;
            var start = Index(grid, from);
            bestCost[start] = 0f;
            open.Add(new OpenEntry(from, 0f, Heuristic(from, to), sequence++));

            while (open.Count > 0)
            {
                var entry = PopBest(open);
                var index = Index(grid, entry.Cell);
                if (closed[index])
                    continue;
                closed[index] = true;

                if (entry.Cell == to)
                    return Rebuild(grid, cameFrom, index);

                foreach (var next in grid.Neighbours(entry.Cell))
                {
                    if (!grid.IsWalkable(next))
                        continue;

                    var nextIndex = Index(grid, next);
                    if (closed[nextIndex])
                        continue;

                    var cost = bestCost[index] + StepCost(enterCost, next);
                    if (cost >= bestCost[nextIndex])
                        continue;

                    bestCost[nextIndex] = cost;
                    cameFrom[nextIndex] = index;
                    open.Add(new OpenEntry(next, cost, Heuristic(next, to), sequence++));
                }
            }

            return null;
        }

        private static float StepCost(Func<Vector2Int, float> enterCost, Vector2Int cell)
        {
            if (enterCost == null)
                return BaseStepCost;

            var cost = enterCost(cell);
            if (float.IsNaN(cost) || cost < BaseStepCost)
                throw new ArgumentException(
                    $"Вартість входу в клітинку {cell} дорівнює {cost}, а має бути не менше {BaseStepCost}",
                    nameof(enterCost));
            return cost;
        }

        private static float Heuristic(Vector2Int a, Vector2Int b) =>
            (Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y)) * BaseStepCost;

        private static int Index(GridMap grid, Vector2Int cell) => cell.y * grid.Width + cell.x;

        // Відкритий список шукаємо лінійно: клітинок щонайбільше кілька сотень.
        // Нічия: менше f, потім менше h, потім раніше додана клітинка.
        private static OpenEntry PopBest(List<OpenEntry> open)
        {
            var bestAt = 0;
            for (var i = 1; i < open.Count; i++)
            {
                if (open[i].IsBetterThan(open[bestAt]))
                    bestAt = i;
            }

            var best = open[bestAt];
            open[bestAt] = open[open.Count - 1];
            open.RemoveAt(open.Count - 1);
            return best;
        }

        private static List<Vector2Int> Rebuild(GridMap grid, int[] cameFrom, int last)
        {
            var path = new List<Vector2Int>();
            for (var index = last; index != -1; index = cameFrom[index])
                path.Add(new Vector2Int(index % grid.Width, index / grid.Width));
            path.Reverse();
            return path;
        }

        private readonly struct OpenEntry
        {
            public readonly Vector2Int Cell;
            public readonly float H;
            public readonly float F;
            public readonly int Sequence;

            public OpenEntry(Vector2Int cell, float g, float h, int sequence)
            {
                Cell = cell;
                H = h;
                F = g + h;
                Sequence = sequence;
            }

            public bool IsBetterThan(OpenEntry other)
            {
                if (F != other.F)
                    return F < other.F;
                if (H != other.H)
                    return H < other.H;
                return Sequence < other.Sequence;
            }
        }
    }
}
