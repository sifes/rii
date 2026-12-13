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
        }

        public Sprite Panel { get; }
        public Sprite Frame { get; }
        public Sprite BoldFrame { get; }

        /// <summary>М'яке світіння навколо панелі.</summary>
        public Sprite Glow { get; }

        public Sprite Coin { get; }
        public Sprite Heart { get; }
        public Sprite Lamp { get; }

        public void Dispose() => _painter.Dispose();

        // Рамка завтовшки thickness точок; коли товщина не менша за розмір — суцільна панель.
        private Sprite PaintFrame(string name, float thickness) => _painter.Paint(name, (u, v) =>
        {
            var depth = DepthInside(u, v, PanelSize, 0f);
            return Mathf.Clamp01(depth + 0.5f) * Mathf.Clamp01(thickness - depth + 0.5f);
        }, PanelSize, PixelsPerUnit, PanelBorder);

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
