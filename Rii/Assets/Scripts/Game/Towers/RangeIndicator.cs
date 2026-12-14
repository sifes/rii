using Rii.Game.Config;
using Rii.Game.Grid;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Коло дальності відкритої вежі, а без неї — під курсором: для поставленої вежі — її власне,
    /// для решти клітинок — вежі, вибраної для будівництва.
    /// Де її можна поставити, видно ще й прозорий силует.
    /// </summary>
    public sealed class RangeIndicator : MonoBehaviour
    {
        private CellHighlighter _highlighter;
        private TowerBuilder _towers;
        private TowerInspector _inspector;
        private ShapeFactory _shapes;
        private SpriteRenderer _disc;
        private SpriteRenderer _ghost;

        public bool IsVisible => _disc.enabled;

        /// <summary>Чи видно силует вежі, яку збираються поставити.</summary>
        public bool IsGhostVisible => _ghost.enabled;

        /// <summary>Радіус показаного кола в клітинках.</summary>
        public float Radius => _disc.transform.localScale.x * 0.5f;

        public void Init(CellHighlighter highlighter, TowerBuilder towers, TowerInspector inspector,
            ShapeFactory shapes)
        {
            _highlighter = highlighter;
            _towers = towers;
            _inspector = inspector;
            _shapes = shapes;
            _disc = SpriteObjects.Create(transform, "Range", shapes.RangeDisc, Palette.Range,
                SortingOrders.Range, Vector2.zero, 1f);
            _disc.enabled = false;
            _ghost = SpriteObjects.Create(transform, "Ghost", shapes.Square, Palette.Ghost,
                SortingOrders.Ghost, Vector2.zero, Tower.BodyScale);
            _ghost.enabled = false;
        }

        public void Refresh()
        {
            _disc.enabled = false;
            _ghost.enabled = false;
            if (_inspector.Current != null)
            {
                ShowDisc(_inspector.Current.Cell, _inspector.Current.Config);
                return;
            }
            if (!(_highlighter.HoveredCell is { } cell))
                return;

            var config = _towers.TryGetTower(cell, out var tower) ? tower.Config : _towers.Selected;
            if (_towers.CanPlace(cell))
            {
                _ghost.sprite = _shapes.ForTower(_towers.Selected);
                _ghost.transform.localPosition = CellMath.CellCenter(cell);
                _ghost.enabled = true;
            }

            if (config != null)
                ShowDisc(cell, config);
        }

        private void ShowDisc(Vector2Int cell, TowerConfig config)
        {
            if (config.Range <= 0f)
                return;

            var diameter = config.Range * 2f;
            _disc.transform.localPosition = CellMath.CellCenter(cell);
            _disc.transform.localScale = new Vector3(diameter, diameter, 1f);
            _disc.enabled = true;
        }

        private void LateUpdate()
        {
            if (_disc != null)
                Refresh();
        }
    }
}
