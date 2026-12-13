using System.Collections.Generic;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Navigation
{
    /// <summary>
    /// Пунктир прогнозованого маршруту Рою від входу до Ядра:
    /// точки в центрах клітинок і посередині між сусідніми.
    /// </summary>
    public sealed class RoutePreview : MonoBehaviour
    {
        private const float DotScale = 0.14f;

        private readonly List<SpriteRenderer> _dots = new List<SpriteRenderer>();
        private ShapeFactory _shapes;

        /// <summary>Скільки точок зараз видно.</summary>
        public int VisibleDots { get; private set; }

        public void Init(ShapeFactory shapes)
        {
            _shapes = shapes;
        }

        /// <param name="path">Маршрут або null, якщо шляху немає: тоді пунктир ховається.</param>
        public void Show(IReadOnlyList<Vector2Int> path)
        {
            VisibleDots = 0;
            if (path != null)
            {
                for (var i = 0; i < path.Count; i++)
                {
                    var center = CellMath.CellCenter(path[i]);
                    if (i > 0)
                        PlaceDot((CellMath.CellCenter(path[i - 1]) + center) * 0.5f);
                    PlaceDot(center);
                }
            }

            for (var i = VisibleDots; i < _dots.Count; i++)
                _dots[i].enabled = false;
        }

        private void PlaceDot(Vector2 position)
        {
            if (VisibleDots == _dots.Count)
            {
                _dots.Add(SpriteObjects.Create(transform, $"Dot {_dots.Count}", _shapes.Circle,
                    Palette.Route, SortingOrders.Route, position, DotScale));
            }

            var dot = _dots[VisibleDots++];
            dot.transform.localPosition = position;
            dot.enabled = true;
        }
    }
}
