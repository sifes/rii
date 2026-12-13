using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rii.Game.Visual
{
    /// <summary>
    /// Малює білі спрайти за формулою прозорості й володіє їхніми текстурами,
    /// доки не викличуть <see cref="Dispose"/>.
    /// </summary>
    public sealed class SpritePainter : IDisposable
    {
        private const int Samples = 4;

        private readonly List<Object> _owned = new List<Object>();

        /// <param name="alpha">Прозорість у точці (u, v), де u і v від −0,5 до 0,5 відносно центру.</param>
        /// <param name="border">Край у точках текстури, який не розтягується; 0 — спрайт без країв.</param>
        public Sprite Paint(string name, Func<float, float, float> alpha, int resolution, float pixelsPerUnit,
            int border = 0)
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
                    var a = (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha(u, v)) * 255f);
                    pixels[y * resolution + x] = new Color32(255, 255, 255, a);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            var sprite = Sprite.Create(texture, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f),
                pixelsPerUnit, 0, SpriteMeshType.FullRect, Vector4.one * border);
            sprite.name = name;
            sprite.hideFlags = HideFlags.DontSave;

            _owned.Add(sprite);
            _owned.Add(texture);
            return sprite;
        }

        /// <summary>Те саме для фігури, заданої умовою «точка всередині»; край згладжується.</summary>
        public Sprite PaintSolid(string name, Func<float, float, bool> inside, int resolution, float pixelsPerUnit)
        {
            return Paint(name, (u, v) =>
            {
                var hits = 0;
                for (var i = 0; i < Samples * Samples; i++)
                {
                    var du = ((i % Samples + 0.5f) / Samples - 0.5f) / resolution;
                    var dv = ((i / Samples + 0.5f) / Samples - 0.5f) / resolution;
                    if (inside(u + du, v + dv))
                        hits++;
                }
                return hits / (float)(Samples * Samples);
            }, resolution, pixelsPerUnit);
        }

        public void Dispose()
        {
            foreach (var owned in _owned)
            {
                if (owned != null)
                    Object.Destroy(owned);
            }
            _owned.Clear();
        }
    }
}
