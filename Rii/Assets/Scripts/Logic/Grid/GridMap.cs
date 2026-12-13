using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rii.Grid
{
    /// <summary>
    /// Стан поля: розмір, вхід Рою, Ядро і клітинки, зайняті вежами.
    /// Вороги ходять лише у 4 напрямках, тож сусідів у клітинки щонайбільше чотири.
    /// </summary>
    public sealed class GridMap
    {
        // Фіксований порядок сусідів робить пошук шляху детермінованим: →, ↑, ←, ↓.
        private static readonly Vector2Int[] Directions =
        {
            Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down,
        };

        private readonly bool[,] _blocked;

        public GridMap(int width, int height, Vector2Int entrance, Vector2Int core)
        {
            if (width < 2 || height < 2)
                throw new ArgumentException($"Поле має бути щонайменше 2×2, отримано {width}×{height}.");

            Width = width;
            Height = height;
            _blocked = new bool[width, height];

            if (!IsInside(entrance))
                throw new ArgumentException($"Вхід {entrance} поза полем {width}×{height}.", nameof(entrance));
            if (!IsInside(core))
                throw new ArgumentException($"Ядро {core} поза полем {width}×{height}.", nameof(core));
            if (entrance == core)
                throw new ArgumentException("Вхід і Ядро не можуть бути в одній клітинці.");

            Entrance = entrance;
            Core = core;
        }

        public int Width { get; }
        public int Height { get; }
        public Vector2Int Entrance { get; }
        public Vector2Int Core { get; }

        public bool IsInside(Vector2Int cell) =>
            cell.x >= 0 && cell.y >= 0 && cell.x < Width && cell.y < Height;

        /// <summary>На клітинці стоїть вежа.</summary>
        public bool IsBlocked(Vector2Int cell) => IsInside(cell) && _blocked[cell.x, cell.y];

        /// <summary>Вхід або Ядро: на них будувати не можна.</summary>
        public bool IsReserved(Vector2Int cell) => cell == Entrance || cell == Core;

        public bool IsWalkable(Vector2Int cell) => IsInside(cell) && !_blocked[cell.x, cell.y];

        public void SetBlocked(Vector2Int cell, bool blocked)
        {
            if (!IsInside(cell))
                throw new ArgumentOutOfRangeException(nameof(cell), $"Клітинка {cell} поза полем.");
            if (blocked && IsReserved(cell))
                throw new InvalidOperationException($"Клітинку {cell} зарезервовано під вхід або Ядро.");

            _blocked[cell.x, cell.y] = blocked;
        }

        public IEnumerable<Vector2Int> Neighbours(Vector2Int cell)
        {
            foreach (var direction in Directions)
            {
                var next = cell + direction;
                if (IsInside(next))
                    yield return next;
            }
        }
    }
}
