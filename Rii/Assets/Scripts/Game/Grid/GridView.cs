using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Grid
{
    /// <summary>Малює клітинки поля, вхід Рою і Ядро.</summary>
    public sealed class GridView : MonoBehaviour
    {
        private const float CellScale = 0.92f;
        private const float EntranceScale = 0.6f;
        private const float CoreScale = 0.72f;

        public int CellCount { get; private set; }

        public void Build(GridMap grid, ShapeFactory shapes)
        {
            for (var x = 0; x < grid.Width; x++)
            {
                for (var y = 0; y < grid.Height; y++)
                {
                    var cell = new Vector2Int(x, y);
                    SpriteObjects.Create(transform, $"Cell {x},{y}", shapes.Square, Palette.Cell,
                        SortingOrders.Cells, CellMath.CellCenter(cell), CellScale);
                    CellCount++;
                }
            }

            SpriteObjects.Create(transform, "Entrance", shapes.Diamond, Palette.Swarm,
                SortingOrders.Markers, CellMath.CellCenter(grid.Entrance), EntranceScale, shapes.Glow);
            SpriteObjects.Create(transform, "Core", shapes.Circle, Palette.Player,
                SortingOrders.Markers, CellMath.CellCenter(grid.Core), CoreScale, shapes.Glow);
        }
    }
}
