using System;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>
    /// Тимчасові фігури інтерфейсу, намальовані кодом: заокруглені панелі, рамки й іконки.
    /// Власник має викликати <see cref="Dispose"/>.
    /// </summary>
    public sealed class UiShapes : IDisposable
    {
        /// <summary>На скільки пікселів макета світіння виходить за край картки.</summary>
        public const float GlowSpread = 12f;

        /// <summary>Висота <see cref="Stroke"/> і діаметр <see cref="Dot"/> разом із м'яким краєм.</summary>
        public const float StrokeSize = 4f;
        public const float DotSize = 9f;

        // Дві точки текстури на піксель макета, щоб краї лишалися чіткими у великому вікні.
        private const float Density = 2f;
        private const float PixelsPerUnit = 100f * Density;
        private const float CornerRadius = 8f * Density;
        private const int PanelSize = 40;
        private const int PanelBorder = 18;
        private const int GlowSize = 88;
        private const int GlowBorder = 42;
        private const float GlowAlpha = 0.2f;
        private const int IconSize = 64;
        private const int TileSize = 40;
        private const int StarSize = 128;
        private const float StarRim = 4f;
        private const float StarInner = 0.47f;
        private const float HaloAlpha = 0.32f;

        private readonly SpritePainter _painter = new SpritePainter();

        public UiShapes()
        {
            Panel = PaintFrame("Panel", PanelSize);
            Frame = PaintFrame("Frame", 1f * Density);
            BoldFrame = PaintFrame("BoldFrame", 2f * Density);
            Glow = _painter.Paint("Glow", (u, v) =>
            {
                const float spread = GlowSpread * Density;
                var fade = 1f - Mathf.Clamp01(-DepthInside(u, v, GlowSize, spread) / spread);
                return GlowAlpha * fade * fade;
            }, GlowSize, PixelsPerUnit, GlowBorder);

            Coin = _painter.PaintSolid("Coin", (u, v) =>
            {
                var radius = Mathf.Sqrt(u * u + v * v);
                return radius < 0.5f && radius > 0.275f;
            }, IconSize, PixelsPerUnit);
            Heart = _painter.PaintSolid("Heart", (u, v) =>
            {
                var x = u * 2.4f;
                var y = v * 2.4f + 0.1f;
                var body = x * x + y * y - 1f;
                return body * body * body - x * x * y * y * y < 0f;
            }, IconSize, PixelsPerUnit);
            Lamp = _painter.PaintSolid("Lamp", (u, v) =>
            {
                var bulb = u * u + (v - 0.14f) * (v - 0.14f) < 0.33f * 0.33f;
                var neck = Mathf.Abs(u) < 0.16f && v > -0.28f && v < 0f;
                var cap = Mathf.Abs(u) < 0.16f && v > -0.46f && v < -0.34f;
                return bulb || neck || cap;
            }, IconSize, PixelsPerUnit);
            Arrow = _painter.PaintSolid("Arrow", (u, v) =>
            {
                var shaft = Mathf.Abs(v) < 0.05f && u > -0.36f && u < 0.4f;
                var head = u > -0.46f && u < -0.06f && Mathf.Abs(Mathf.Abs(v) - (u + 0.38f)) < 0.07f;
                return shaft || head;
            }, IconSize, PixelsPerUnit);
            Lock = _painter.PaintSolid("Lock", (u, v) =>
            {
                var body = Mathf.Abs(u) < 0.44f && v > -0.5f && v < 0.12f;
                var arch = new Vector2(u, Mathf.Max(v - 0.28f, 0f)).magnitude;
                return body || (v >= 0.12f && arch < 0.22f && arch > 0.14f);
            }, IconSize, PixelsPerUnit);
            Star = _painter.Paint("Star",
                (u, v) => Mathf.Clamp01(StarDepth(u, v) * StarSize + 0.5f), StarSize, PixelsPerUnit);
            StarFrame = _painter.Paint("StarFrame", (u, v) =>
            {
                var depth = StarDepth(u, v) * StarSize;
                return Mathf.Clamp01(depth + 0.5f) * Mathf.Clamp01(StarRim - depth + 0.5f);
            }, StarSize, PixelsPerUnit);
            Disc = _painter.Paint("Disc",
                (u, v) => Mathf.Clamp01((0.5f - Mathf.Sqrt(u * u + v * v)) * IconSize + 0.5f),
                IconSize, PixelsPerUnit, IconSize / 2 - 1);
            Stroke = _painter.Paint("Stroke", (u, v) => (0.5f - Mathf.Abs(v)) * StrokeSize,
                (int)(StrokeSize * Density), PixelsPerUnit);
            Dot = _painter.Paint("Dot", (u, v) => (0.5f - Mathf.Sqrt(u * u + v * v)) * DotSize,
                (int)(DotSize * Density), PixelsPerUnit);
            Halo = _painter.Paint("Halo", (u, v) =>
            {
                var fade = Mathf.Clamp01(1f - 2f * Mathf.Sqrt(u * u + v * v));
                return HaloAlpha * fade * fade;
            }, IconSize, PixelsPerUnit);
            Fade = _painter.Paint("Fade", (u, v) => 0.5f - u, IconSize, PixelsPerUnit);
            CellTile = _painter.Paint("CellTile",
                (u, v) => Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) < 0.43f ? 1f : 0f, TileSize, PixelsPerUnit);
        }

        public Sprite Panel { get; }
        public Sprite Frame { get; }
        public Sprite BoldFrame { get; }

        /// <summary>М'яке світіння навколо панелі.</summary>
        public Sprite Glow { get; }

        public Sprite Coin { get; }
        public Sprite Heart { get; }
        public Sprite Lamp { get; }

        /// <summary>Стрілка «Назад».</summary>
        public Sprite Arrow { get; }
        public Sprite Lock { get; }

        /// <summary>П'ятикутна зірка за перемогу і її контур.</summary>
        public Sprite Star { get; }
        public Sprite StarFrame { get; }

        /// <summary>Круг; розтягнутий, стає смужкою із заокругленими кінцями.</summary>
        public Sprite Disc { get; }

        /// <summary>Лінія графіка: краї згладжено, тож її можна повертати на будь-який кут.</summary>
        public Sprite Stroke { get; }

        /// <summary>Точка графіка.</summary>
        public Sprite Dot { get; }

        /// <summary>Кругле світіння навколо фігури.</summary>
        public Sprite Halo { get; }

        /// <summary>Перехід зліва направо: від непрозорого до прозорого.</summary>
        public Sprite Fade { get; }

        /// <summary>Одна клітинка поля з проміжком довкола.</summary>
        public Sprite CellTile { get; }

        /// <summary>Розмір клітинки <see cref="CellTile"/> у пікселях макета без масштабу.</summary>
        public const float CellTileSize = TileSize / Density;

        /// <summary>Висота смужки з <see cref="Disc"/> у пікселях макета без масштабу.</summary>
        public const float DiscSize = IconSize / Density;

        public void Dispose() => _painter.Dispose();

        // Рамка завтовшки thickness точок; коли товщина не менша за розмір — суцільна панель.
        private Sprite PaintFrame(string name, float thickness) => _painter.Paint(name, (u, v) =>
        {
            var depth = DepthInside(u, v, PanelSize, 0f);
            return Mathf.Clamp01(depth + 0.5f) * Mathf.Clamp01(thickness - depth + 0.5f);
        }, PanelSize, PixelsPerUnit, PanelBorder);

        // Відстань углиб п'ятикутної зірки радіусом 0,5 від її краю; зовні від'ємна.
        private static float StarDepth(float u, float v)
        {
            const float radius = 0.5f;
            // Зірка нижча за коло, у яке вписана, тож без зсуву її центр був би зависоко.
            const float half = Mathf.PI / 5f;
            v += (1f - Mathf.Cos(half)) * radius * 0.5f;

            // Усі десять половин променя однакові: зводимо кут до однієї, від вершини до западини.
            var angle = Mathf.PingPong(Mathf.Atan2(Mathf.Abs(u), v), half);
            var distance = new Vector2(u, v).magnitude;
            var point = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * distance;
            var tip = new Vector2(0f, radius);
            var notch = new Vector2(Mathf.Sin(half), Mathf.Cos(half)) * radius * StarInner;
            var edge = (notch - tip).normalized;
            var offset = point - tip;
            return edge.x * -offset.y + edge.y * offset.x;
        }

        // Відстань у точках від краю заокругленого квадрата; зовні від'ємна.
        private static float DepthInside(float u, float v, int size, float margin)
        {
            var straight = size * 0.5f - margin - CornerRadius;
            var x = Mathf.Abs(u) * size - straight;
            var y = Mathf.Abs(v) * size - straight;
            var corner = new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f)).magnitude;
            return CornerRadius - corner - Mathf.Min(Mathf.Max(x, y), 0f);
        }
    }
}
