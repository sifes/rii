using System;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Grid
{
    /// <summary>
    /// Підсвічує клітинку поля під курсором миші. Якщо задано <see cref="CanAct"/>,
    /// рамка зелена там, де дія можлива, і червона там, де ні.
    /// </summary>
    public sealed class CellHighlighter : MonoBehaviour
    {
        private GridMap _grid;
        private Camera _camera;
        private SpriteRenderer _marker;

        /// <summary>Клітинка під курсором або null, якщо курсор поза полем.</summary>
        public Vector2Int? HoveredCell { get; private set; }

        /// <summary>Чи можна діяти на клітинці; null — рамка нейтральна.</summary>
        public Func<Vector2Int, bool> CanAct { get; set; }

        /// <summary>Чи закрито точку екрана інтерфейсом; null — інтерфейсу немає.</summary>
        public Func<Vector2, bool> IsCovered { get; set; }

        public Color CurrentColor => _marker.color;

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

            var pointer = mouse.position.ReadValue();
            if (IsCovered != null && IsCovered(pointer))
            {
                Hide();
                return;
            }

            ShowAt(CellMath.CellAt(_camera.ScreenToWorldPoint(pointer)));
        }

        /// <summary>Показує рамку на клітинці; поза полем ховає її.</summary>
        public void ShowAt(Vector2Int cell)
        {
            if (!_grid.IsInside(cell))
            {
                Hide();
                return;
            }

            HoveredCell = cell;
            _marker.transform.localPosition = CellMath.CellCenter(cell);
            _marker.color = CanAct == null ? Palette.Hover : CanAct(cell) ? Palette.Allowed : Palette.Denied;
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
