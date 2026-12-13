using System.Collections.Generic;
using System.Globalization;
using Rii.Adaptation;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>
    /// Графік сили Рою за макетом docs/mockups/etap-3.pen: точка на кожну зіграну хвилю,
    /// межі k суцільними лініями, старт — пунктиром.
    /// </summary>
    public sealed class FactorGraph : MonoBehaviour
    {
        public const float Height = 132f;

        private const float Left = 56f;
        private const float Right = 22f;
        private const float Top = 42f;
        private const float PlotHeight = 60f;
        private const float LabelLeft = 14f;
        private const float LabelHeight = 16f;
        private const float LevelWidth = 32f;
        private const float TickWidth = 24f;
        private const float TicksTop = 110f;
        private const float DashStep = 10f;

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly NumberFormatInfo Comma = new NumberFormatInfo { NumberDecimalSeparator = "," };

        private readonly List<RectTransform> _points = new List<RectTransform>();
        private readonly List<string> _levels = new List<string>();

        private UiFactory _ui;
        private float _width;

        /// <summary>Точки зіграних хвиль, від першої.</summary>
        public IReadOnlyList<RectTransform> Points => _points;

        /// <summary>Підписи рівнів k, згори вниз.</summary>
        public IReadOnlyList<string> Levels => _levels;

        /// <param name="width">Ширина всього графіка в пікселях макета.</param>
        public void Init(UiFactory ui, float width)
        {
            _ui = ui;
            _width = width - Left - Right;
            ui.Panel(transform, "Back", Palette.Background, ui.Shapes.Panel).Stretch();
            ui.Label(transform, "Title", "Сила Рою за хвилями", 14f, Palette.TextMuted)
                .Place(TopLeft, LabelLeft, 8f, width - 2f * LabelLeft, 20f);
        }

        /// <summary>Малює графік. Викликати один раз, коли рівень закінчено.</summary>
        /// <param name="factors">k кожної зіграної хвилі, починаючи з першої.</param>
        public void Show(IReadOnlyList<float> factors, FactorRange range, int totalWaves)
        {
            var axes = new FactorAxes(range, totalWaves);
            foreach (var level in axes.Levels)
                DrawLevel(level, Down(axes.Y(level)), isDashed: level == range.Start);
            foreach (var wave in axes.Ticks)
                _ui.Label(transform, "Wave" + wave, wave.ToString(), 12f, Palette.TextMuted, align: TextAlignmentOptions.Center)
                    .Place(TopLeft, Left + axes.X(wave) * _width - TickWidth / 2f, TicksTop, TickWidth, LabelHeight);

            var places = new Vector2[factors.Count];
            for (var i = 0; i < places.Length; i++)
                places[i] = new Vector2(Left + axes.X(i + 1) * _width, -Down(axes.Y(factors[i])));
            // Спершу всі відрізки, щоб точки лежали поверх них.
            for (var i = 1; i < places.Length; i++)
                DrawSegment(places[i - 1], places[i]);
            foreach (var place in places)
                DrawPoint(place);
        }

        // Скільки пікселів від верху графіка до цієї висоти.
        private static float Down(float height) => Top + (1f - height) * PlotHeight;

        private void DrawLevel(float level, float y, bool isDashed)
        {
            var text = level.ToString("0.##", Comma);
            _levels.Add(text);
            _ui.Label(transform, "Level", text, 12f, Palette.TextMuted, align: TextAlignmentOptions.Right)
                .Place(TopLeft, LabelLeft, y - LabelHeight / 2f, LevelWidth, LabelHeight);

            var color = isDashed ? Palette.TextMuted : Palette.Line;
            var step = isDashed ? DashStep : _width;
            var length = isDashed ? DashStep / 2f : _width;
            for (var x = 0f; x < _width; x += step)
                _ui.Panel(transform, "Line", color)
                    .Place(TopLeft, Left + x, y - 0.5f, Mathf.Min(length, _width - x), 1f);
        }

        private void DrawSegment(Vector2 from, Vector2 to)
        {
            var offset = to - from;
            var line = _ui.Panel(transform, "Segment", Palette.Swarm, _ui.Shapes.Stroke);
            line.preserveAspect = false;
            PutCenter(line.rectTransform, (from + to) / 2f, new Vector2(offset.magnitude, UiShapes.StrokeSize));
            line.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg);
        }

        private void DrawPoint(Vector2 place)
        {
            var point = _ui.Panel(transform, "Point", Palette.Swarm, _ui.Shapes.Dot).rectTransform;
            PutCenter(point, place, Vector2.one * UiShapes.DotSize);
            _points.Add(point);
        }

        private static void PutCenter(RectTransform rect, Vector2 place, Vector2 size)
        {
            rect.anchorMin = rect.anchorMax = TopLeft;
            rect.pivot = Vector2.one * 0.5f;
            rect.sizeDelta = size;
            rect.anchoredPosition = place;
        }
    }
}
