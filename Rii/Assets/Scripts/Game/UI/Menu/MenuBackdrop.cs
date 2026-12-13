using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>
    /// Тло головного меню: шматок поля, де Рій обходить вежі. Координати — з макета,
    /// а все разом притиснуте до правого краю вікна.
    /// </summary>
    public sealed class MenuBackdrop : MonoBehaviour
    {
        private const float FieldLeft = 510f;
        private const float FieldWidth = HudLayout.ReferenceWidth - FieldLeft;
        private const float FadeWidth = 270f;
        private const float Cell = 90f;
        private const float FirstLine = 596f;
        private const float LineWidth = 3f;
        private const float DotStep = 30f;
        private const float DotSize = 10f;
        private const float CoreSize = 92f;

        // Лінії з запасом: у вузькому вікні полотно вище за макет.
        private const int LinesOutside = 8;

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 Core = new Vector2(1180f, 405f);

        private static readonly Vector2[] Route =
        {
            new Vector2(550f, 405f), new Vector2(730f, 405f), new Vector2(730f, 135f), new Vector2(910f, 135f),
            new Vector2(910f, 585f), new Vector2(1180f, 585f), new Vector2(1180f, 435f),
        };

        private UiFactory _ui;
        private Transform _frame;

        public void Init(UiFactory ui, ShapeFactory shapes)
        {
            _ui = ui;

            var field = ui.Panel(transform, "Field", Palette.Cell).rectTransform;
            AttachRight(field, FieldWidth);
            for (var x = FirstLine - FieldLeft; x < FieldWidth; x += Cell)
                AddColumnLine(field, x);

            _frame = ui.Group(transform, "Frame")
                .Place(new Vector2(1f, 0.5f), 0f, 0f, HudLayout.ReferenceWidth, HudLayout.ReferenceHeight);
            var rows = Mathf.RoundToInt(HudLayout.ReferenceHeight / Cell);
            for (var i = -LinesOutside; i <= rows + LinesOutside; i++)
                ui.Panel(_frame, "Row", Palette.Background)
                    .Place(TopLeft, FieldLeft, i * Cell - LineWidth / 2f, FieldWidth, LineWidth);

            AddRoute();
            AddTowers(shapes);
            AddSwarm(shapes);
            AddFigure(shapes.Circle, Palette.Player, Core.x, Core.y, CoreSize);

            // Ліворуч поле розчиняється в тлі, де стоять кнопки.
            var fade = ui.Panel(transform, "Fade", Palette.Background, ui.Shapes.Fade);
            fade.preserveAspect = false;
            AttachRight(fade.rectTransform, FieldWidth);
            fade.rectTransform.offsetMax = new Vector2(FadeWidth - FieldWidth, 0f);
        }

        private void AddTowers(ShapeFactory shapes)
        {
            foreach (var y in new[] { 225f, 315f, 585f })
                AddFigure(shapes.Square, Palette.Player, 820f, y, 56f);
            AddFigure(shapes.Target, Palette.Player, 820f, 405f, 64f);
            AddFigure(shapes.Cross, Palette.Player, 820f, 495f, 56f);
            AddFigure(shapes.Hourglass, Palette.Player, 1000f, 315f, 56f);
            AddFigure(shapes.Square, Palette.Player, 1000f, 405f, 56f);
        }

        private void AddSwarm(ShapeFactory shapes)
        {
            AddFigure(shapes.Hexagon, Palette.Swarm, 586f, 405f, 56f);
            AddFigure(shapes.Triangle, Palette.Swarm, 685f, 405f, 44f);
            AddFigure(shapes.Hexagon, Palette.Swarm, 730f, 306f, 56f);
            AddFigure(shapes.Diamond, Palette.Swarm, 730f, 189f, 22f);
            AddFigure(shapes.Diamond, Palette.Swarm, 730f, 153f, 22f);
            AddFigure(shapes.Diamond, Palette.Swarm, 770f, 135f, 22f);
            AddFigure(shapes.Diamond, Palette.Swarm, 811f, 135f, 22f);
            AddFigure(shapes.Triangle, Palette.Swarm, 883f, 135f, 44f);
            AddFigure(shapes.Hexagon, Palette.Swarm, 910f, 261f, 56f);
        }

        // Смуга на всю висоту вікна біля правого краю.
        private static void AttachRight(RectTransform rect, float width)
        {
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-width, 0f);
            rect.offsetMax = Vector2.zero;
        }

        private void AddColumnLine(Transform field, float x)
        {
            var line = _ui.Panel(field, "Column", Palette.Background).rectTransform;
            line.anchorMin = Vector2.zero;
            line.anchorMax = new Vector2(0f, 1f);
            line.offsetMin = new Vector2(x - LineWidth / 2f, 0f);
            line.offsetMax = new Vector2(x + LineWidth / 2f, 0f);
        }

        private void AddRoute()
        {
            for (var i = 0; i + 1 < Route.Length; i++)
            {
                var length = Vector2.Distance(Route[i], Route[i + 1]);
                for (var passed = 0f; passed < length; passed += DotStep)
                {
                    var point = Vector2.MoveTowards(Route[i], Route[i + 1], passed);
                    Put(_ui.Shapes.Disc, Palette.Route, point.x, point.y, DotSize);
                }
            }
        }

        private void AddFigure(Sprite sprite, Color color, float x, float y, float size)
        {
            Put(_ui.Shapes.Halo, color, x, y, size * 2f);
            Put(sprite, color, x, y, size);
        }

        private void Put(Sprite sprite, Color color, float x, float y, float size) =>
            _ui.Panel(_frame, sprite.name, color, sprite).Place(TopLeft, x - size / 2f, y - size / 2f, size, size);
    }
}
