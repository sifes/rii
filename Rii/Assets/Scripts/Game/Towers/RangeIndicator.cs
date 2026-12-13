using Rii.Game.Grid;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Коло дальності під курсором: для поставленої вежі — її власне,
    /// для решти клітинок — вежі, вибраної для будівництва.
    /// </summary>
    public sealed class RangeIndicator : MonoBehaviour
    {
        private CellHighlighter _highlighter;
        private TowerBuilder _towers;
        private SpriteRenderer _disc;

        public bool IsVisible => _disc.enabled;

        /// <summary>Радіус показаного кола в клітинках.</summary>
        public float Radius => _disc.transform.localScale.x * 0.5f;

        public void Init(CellHighlighter highlighter, TowerBuilder towers, ShapeFactory shapes)
        {
            _highlighter = highlighter;
            _towers = towers;
            _disc = SpriteObjects.Create(transform, "Range", shapes.RangeDisc, Palette.Range,
                SortingOrders.Range, Vector2.zero, 1f);
            _disc.enabled = false;
        }

        public void Refresh()
        {
            _disc.enabled = false;
            if (!(_highlighter.HoveredCell is { } cell))
                return;

            var config = _towers.TryGetTower(cell, out var tower) ? tower.Config : _towers.Selected;
            if (config == null || config.Range <= 0f)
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
