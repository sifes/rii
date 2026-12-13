using System;
using System.Collections.Generic;
using Rii.Grid;
using UnityEngine;

namespace Rii.Navigation
{
    /// <summary>Прокладає маршрути до Ядра з урахуванням теплокарти й обережності ворога.</summary>
    public sealed class Navigator
    {
        private readonly GridMap _grid;

        public Navigator(GridMap grid)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            Danger = new DangerMap(grid);
        }

        public DangerMap Danger { get; }

        /// <param name="caution">Коефіцієнт α з GDD: 0 — найкоротший шлях.</param>
        /// <returns>Клітинки від <paramref name="from"/> до Ядра або null, якщо шляху немає.</returns>
        public List<Vector2Int> FindPath(Vector2Int from, float caution)
        {
            if (!(caution >= 0f))
                throw new ArgumentOutOfRangeException(nameof(caution), caution, "Обережність не може бути від'ємною");

            return Pathfinder.FindPath(_grid, from, _grid.Core, cell => Danger.StepCost(cell, caution));
        }

        /// <summary>Маршрут від входу до Ядра.</summary>
        public List<Vector2Int> FindPathFromEntrance(float caution) => FindPath(_grid.Entrance, caution);
    }
}
