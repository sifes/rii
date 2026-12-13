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
        private const float FrameThickness = 0.08f;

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
        }

        public Sprite Square { get; }
        public Sprite Circle { get; }
        public Sprite Diamond { get; }
        public Sprite Frame { get; }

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
        private Sprite Create(string name, Func<float, float, float> alpha)
        {
            var texture = new Texture2D(Resolution, Resolution, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave,
            };

            var pixels = new Color32[Resolution * Resolution];
            for (var y = 0; y < Resolution; y++)
            {
                for (var x = 0; x < Resolution; x++)
                {
                    var u = (x + 0.5f) / Resolution - 0.5f;
                    var v = (y + 0.5f) / Resolution - 0.5f;
                    var a = (byte)Mathf.RoundToInt(alpha(u, v) * 255f);
                    pixels[y * Resolution + x] = new Color32(255, 255, 255, a);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            var sprite = Sprite.Create(texture, new Rect(0, 0, Resolution, Resolution), new Vector2(0.5f, 0.5f), Resolution);
            sprite.name = name;
            sprite.hideFlags = HideFlags.DontSave;

            _owned.Add(sprite);
            _owned.Add(texture);
            return sprite;
        }
    }
}
