using System;
using Rii.Game.Config;
using Rii.Game.Visual;
using Rii.Grid;
using Rii.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>Картка рівня: мінікарта з маршрутом, назва й кількість хвиль або замок і «Скоро».</summary>
    public sealed class LevelCard : MonoBehaviour
    {
        private const float Padding = 16f;
        private const float MapHeight = 180f;
        private const float MapInset = 1f;
        private const float CaptionHeight = 30f;
        private const float CaptionBottom = 12f;
        private const int DotsPerCell = 2;

        // Розмір поля на картці рівня, якого ще немає.
        private static readonly Vector2Int EmptyMap = new Vector2Int(16, 9);

        private UiFactory _ui;
        private Image _glow;
        private Image _frame;

        public bool IsLocked { get; private set; }
        public bool IsSelected { get; private set; }

        /// <summary>Напис праворуч: «15 хвиль» або «Скоро».</summary>
        public string Note { get; private set; }

        public void Init(LevelEntry entry, int number, UiFactory ui, Action onClick)
        {
            _ui = ui;
            IsLocked = !entry.IsPlayable;

            const float spread = -UiShapes.GlowSpread;
            _glow = ui.Panel(transform, "Glow", Palette.Player, ui.Shapes.Glow).Stretch(spread, spread, spread, spread);
            var fill = ui.Panel(transform, "Fill", Palette.Panel, ui.Shapes.Panel, blocksClicks: true).Stretch();
            _frame = ui.Panel(transform, "Frame", Palette.Line, ui.Shapes.Frame).Stretch();

            var map = ui.Panel(transform, "Map", Palette.Background, ui.Shapes.Panel)
                .PlaceRow(Padding, MapHeight, Padding, Padding).transform;
            if (IsLocked)
            {
                AddCells(map, EmptyMap, 0.5f);
                ui.Panel(map, "Lock", Palette.TextMuted, ui.Shapes.Lock).Place(Vector2.one * 0.5f, 0f, 0f, 32f, 32f);
            }
            else
            {
                AddCells(map, new Vector2Int(entry.Level.Width, entry.Level.Height), 1f);
                AddRoute(map, entry.Level);
            }

            Note = IsLocked ? "Скоро" : $"{entry.Waves.ToRules().TotalWaves} хвиль";
            Caption("Title", $"{number}. {entry.Title}", 22f, IsLocked ? Palette.TextMuted : Palette.Text, true,
                TextAlignmentOptions.Left);
            Caption("Note", Note, 16f, Palette.TextMuted, false, TextAlignmentOptions.Right);

            if (!IsLocked)
                ui.MakeClickable(fill, onClick);
            SetSelected(false);
        }

        public void SetSelected(bool isSelected)
        {
            IsSelected = isSelected;
            _glow.enabled = isSelected;
            _frame.sprite = isSelected ? _ui.Shapes.BoldFrame : _ui.Shapes.Frame;
            _frame.color = isSelected ? Palette.Player : Palette.Line;
        }

        private void Caption(string itemName, string text, float size, Color color, bool bold, TextAlignmentOptions align)
        {
            var label = _ui.Label(transform, itemName, text, size, color, bold, align).rectTransform;
            label.anchorMin = Vector2.zero;
            label.anchorMax = new Vector2(1f, 0f);
            label.offsetMin = new Vector2(Padding, CaptionBottom);
            label.offsetMax = new Vector2(-Padding, CaptionBottom + CaptionHeight);
        }

        private void AddCells(Transform map, Vector2Int size, float alpha)
        {
            var color = Palette.Cell;
            color.a = alpha;
            var cells = _ui.Panel(map, "Cells", color, _ui.Shapes.CellTile);
            cells.preserveAspect = false;
            cells.type = Image.Type.Tiled;

            var cell = CellSizeOf(size.y);
            cells.pixelsPerUnitMultiplier = UiShapes.CellTileSize / cell;
            cells.Place(Vector2.one * 0.5f, 0f, 0f, cell * size.x, cell * size.y);
        }

        private void AddRoute(Transform map, LevelConfig level)
        {
            var grid = new GridMap(level.Width, level.Height, level.Entrance, level.Core);
            var route = Pathfinder.FindPath(grid, grid.Entrance, grid.Core);
            for (var i = 0; route != null && i < (route.Count - 1) * DotsPerCell; i++)
            {
                var from = route[i / DotsPerCell];
                var to = route[i / DotsPerCell + 1];
                AddMark(map, level, "Dot", Vector2.Lerp(from, to, i % DotsPerCell / (float)DotsPerCell),
                    _ui.Shapes.Disc, Palette.Route, 4f);
            }

            var entrance = AddMark(map, level, "Entrance", level.Entrance, null, Palette.Swarm, 12f);
            entrance.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            AddMark(map, level, "CoreHalo", level.Core, _ui.Shapes.Halo, Palette.Player, 44f);
            AddMark(map, level, "Core", level.Core, _ui.Shapes.Disc, Palette.Player, 20f);
        }

        private Image AddMark(Transform map, LevelConfig level, string markName, Vector2 cell, Sprite sprite,
            Color color, float size)
        {
            var step = CellSizeOf(level.Height);
            var x = (cell.x - (level.Width - 1) * 0.5f) * step;
            var y = (cell.y - (level.Height - 1) * 0.5f) * step;
            return _ui.Panel(map, markName, color, sprite).Place(Vector2.one * 0.5f, x, y, size, size);
        }

        // Клітинки квадратні, поле займає всю висоту мінікарти.
        private static float CellSizeOf(int rows) => (MapHeight - 2f * MapInset) / rows;
    }
}
