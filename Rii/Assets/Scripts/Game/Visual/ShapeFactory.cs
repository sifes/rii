using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rii.Game.Visual
{
    /// <summary>
    /// Тимчасові спрайти-фігури, які малює код, поки немає фінальної графіки.
    /// Кожен спрайт має розмір 1×1 одиниця світу, тобто одна клітинка.
    /// Власник має викликати <see cref="Dispose"/>, щоб звільнити текстури.
    /// </summary>
    public sealed class ShapeFactory : IDisposable
    {
        private const int Resolution = 64;
        private const int RangeResolution = 256;
        private const float FrameThickness = 0.08f;
        private const float RangeRim = 0.008f;
        private const float RangeFill = 0.12f;

        private readonly List<Object> _owned = new List<Object>();

        public ShapeFactory()
        {
            Square = Create("Square", (u, v) => 1f);
            Circle = Create("Circle", (u, v) => Edge(0.5f - Mathf.Sqrt(u * u + v * v)));
            Diamond = Create("Diamond", (u, v) => Edge(0.5f - (Mathf.Abs(u) + Mathf.Abs(v))));
            Frame = Create("Frame", (u, v) =>
            {
                var distanceToEdge = 0.5f - Mathf.Max(Mathf.Abs(u), Mathf.Abs(v));
                return distanceToEdge <= FrameThickness ? 1f : 0f;
            });
            RangeDisc = Create("RangeDisc", (u, v) =>
            {
                var inside = 0.5f - Mathf.Sqrt(u * u + v * v);
                if (inside < 0f)
                    return 0f;
                return inside < RangeRim ? 1f : RangeFill;
            }, RangeResolution);
        }

        public Sprite Square { get; }
        public Sprite Circle { get; }
        public Sprite Diamond { get; }
        public Sprite Frame { get; }

        /// <summary>Напівпрозоре коло з яскравою межею; деталізоване, бо його сильно збільшують.</summary>
        public Sprite RangeDisc { get; }

        public void Dispose()
        {
            foreach (var owned in _owned)
            {
                if (owned != null)
                    Object.Destroy(owned);
            }
            _owned.Clear();
        }

        // Альфа з м'яким краєм завширшки в один піксель.
        private static float Edge(float signedDistance) => Mathf.Clamp01(signedDistance * Resolution + 0.5f);

        /// <param name="alpha">Прозорість у точці (u, v), де u і v від −0,5 до 0,5 відносно центру.</param>
        private Sprite Create(string name, Func<float, float, float> alpha, int resolution = Resolution)
        {
            var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };

            var pixels = new Color32[resolution * resolution];
            for (var y = 0; y < resolution; y++)
            {
                for (var x = 0; x < resolution; x++)
                {
                    var u = (x + 0.5f) / resolution - 0.5f;
                    var v = (y + 0.5f) / resolution - 0.5f;
                    var a = (byte)Mathf.RoundToInt(alpha(u, v) * 255f);
                    pixels[y * resolution + x] = new Color32(255, 255, 255, a);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            var sprite = Sprite.Create(texture, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution);
            sprite.name = name;
            sprite.hideFlags = HideFlags.DontSave;

            _owned.Add(sprite);
            _owned.Add(texture);
            return sprite;
        }
    }
}
