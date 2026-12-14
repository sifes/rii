using System.Linq;
using Rii.Game.Visual;
using Rii.Grid;
using Rii.Navigation;
using TMPro;
using UnityEngine;

namespace Rii.Game.Debugging
{
    /// <summary>Теплокарта Рою на полі: що небезпечніша клітинка, то вона червоніша; число — її небезпека.</summary>
    public sealed class HeatView : MonoBehaviour
    {
        private const float CellScale = 0.92f;
        private const float MaxAlpha = 0.5f;
        private const float FontSize = 2f;

        private GridMap _grid;
        private DangerMap _danger;
        private SpriteRenderer[,] _cells;
        private TextMeshPro[,] _numbers;

        public bool IsVisible => gameObject.activeSelf;

        /// <summary>Скільки клітинок підсвічено.</summary>
        public int HotCount => _cells.Cast<SpriteRenderer>().Count(cell => cell.enabled);

        public void Init(GridMap grid, DangerMap danger, ShapeFactory shapes, TMP_FontAsset font)
        {
            _grid = grid;
            _danger = danger;
            _cells = new SpriteRenderer[grid.Width, grid.Height];
            _numbers = new TextMeshPro[grid.Width, grid.Height];
            for (var x = 0; x < grid.Width; x++)
            {
                for (var y = 0; y < grid.Height; y++)
                {
                    var center = CellMath.CellCenter(new Vector2Int(x, y));
                    _cells[x, y] = SpriteObjects.Create(transform, $"Heat {x},{y}", shapes.Square, Palette.Denied,
                        SortingOrders.Heat, center, CellScale);
                    _numbers[x, y] = CreateNumber(center, font);
                }
            }
            Refresh();
        }

        public void SetVisible(bool isVisible)
        {
            gameObject.SetActive(isVisible);
            if (isVisible)
                Refresh();
        }

        public void Refresh()
        {
            for (var x = 0; x < _grid.Width; x++)
            {
                for (var y = 0; y < _grid.Height; y++)
                {
                    var danger = _danger.DangerAt(new Vector2Int(x, y));
                    var number = Mathf.RoundToInt(danger);
                    var isHot = number > 0;
                    _cells[x, y].enabled = isHot;
                    _numbers[x, y].enabled = isHot;
                    if (!isHot)
                        continue;

                    var color = Palette.Denied;
                    color.a = MaxAlpha * danger / DangerMap.MaxDanger;
                    _cells[x, y].color = color;
                    _numbers[x, y].text = number.ToString();
                }
            }
        }

        private TextMeshPro CreateNumber(Vector2 center, TMP_FontAsset font)
        {
            var go = new GameObject("Number");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = center;

            var number = go.AddComponent<TextMeshPro>();
            number.font = font;
            number.fontSize = FontSize;
            number.color = Palette.Text;
            number.alignment = TextAlignmentOptions.TopLeft;
            number.textWrappingMode = TextWrappingModes.NoWrap;
            // Лівий верхній кут клітинки: центр зайнято пунктиром.
            number.rectTransform.sizeDelta = new Vector2(0.8f, 0.84f);
            number.sortingOrder = SortingOrders.HeatNumbers;
            return number;
        }
    }
}
