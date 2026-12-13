using System;
using System.Collections.Generic;
using Rii.Navigation;
using UnityEngine;

namespace Rii.Grid
{
    /// <summary>Чому вежу можна чи не можна поставити на клітинку.</summary>
    public enum PlacementResult
    {
        Ok,
        OutOfBounds,
        Reserved,
        Occupied,
        EnemyOnCell,
        BlocksPath,
    }

    /// <summary>
    /// Правила розміщення веж (GDD: «Сітка і лабіринт»): вежа не може закрити Ядру
    /// останній прохід ні від входу, ні від будь-якого ворога на полі.
    /// </summary>
    public static class PlacementRules
    {
        private static readonly Vector2Int[] NoEnemies = Array.Empty<Vector2Int>();

        /// <param name="enemyCells">Поточна й наступна клітинка кожного ворога; null — ворогів немає.</param>
        public static PlacementResult Check(GridMap grid, Vector2Int cell,
            IReadOnlyCollection<Vector2Int> enemyCells = null)
        {
            if (grid == null)
                throw new ArgumentNullException(nameof(grid));

            enemyCells ??= NoEnemies;

            if (!grid.IsInside(cell))
                return PlacementResult.OutOfBounds;
            if (grid.IsReserved(cell))
                return PlacementResult.Reserved;
            if (grid.IsBlocked(cell))
                return PlacementResult.Occupied;
            foreach (var enemyCell in enemyCells)
            {
                if (enemyCell == cell)
                    return PlacementResult.EnemyOnCell;
            }

            grid.SetBlocked(cell, true);
            try
            {
                if (Pathfinder.FindPath(grid, grid.Entrance, grid.Core) == null)
                    return PlacementResult.BlocksPath;

                foreach (var enemyCell in enemyCells)
                {
                    if (grid.IsInside(enemyCell) && Pathfinder.FindPath(grid, enemyCell, grid.Core) == null)
                        return PlacementResult.BlocksPath;
                }

                return PlacementResult.Ok;
            }
            finally
            {
                grid.SetBlocked(cell, false);
            }
        }
    }
}
