using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Grid
{
    /// <summary>Підсвічує клітинку поля під курсором миші.</summary>
    public sealed class CellHighlighter : MonoBehaviour
    {
        private GridMap _grid;
        private Camera _camera;
        private SpriteRenderer _marker;

        /// <summary>Клітинка під курсором або null, якщо курсор поза полем.</summary>
        public Vector2Int? HoveredCell { get; private set; }

        public void Init(GridMap grid, Camera camera, ShapeFactory shapes)
        {
            _grid = grid;
            _camera = camera;
            _marker = SpriteObjects.Create(transform, "Hover", shapes.Frame, Palette.Hover,
                SortingOrders.Hover, Vector2.zero, 1f);
            _marker.enabled = false;
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (_grid == null || _camera == null || mouse == null)
            {
                Hide();
                return;
            }

            Vector2 world = _camera.ScreenToWorldPoint(mouse.position.ReadValue());
            var cell = CellMath.CellAt(world);
            if (!_grid.IsInside(cell))
            {
                Hide();
                return;
            }

            HoveredCell = cell;
            _marker.transform.localPosition = CellMath.CellCenter(cell);
            _marker.enabled = true;
        }

        private void Hide()
        {
            HoveredCell = null;
            if (_marker != null)
                _marker.enabled = false;
        }
    }
}
