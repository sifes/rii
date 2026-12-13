using Rii.Game.Grid;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>Коло дальності вежі, на яку наведено мишу.</summary>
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
            if (_highlighter.HoveredCell is { } cell && _towers.TryGetTower(cell, out var tower))
            {
                var diameter = tower.Config.Range * 2f;
                _disc.transform.localPosition = tower.transform.localPosition;
                _disc.transform.localScale = new Vector3(diameter, diameter, 1f);
                _disc.enabled = true;
            }
            else
            {
                _disc.enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (_disc != null)
                Refresh();
        }
    }
}
