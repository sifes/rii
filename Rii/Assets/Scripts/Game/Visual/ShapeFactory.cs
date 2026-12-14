using System;
using Rii.Game.Config;
using Rii.Waves;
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
        private const float RangeFill = 0.05f;
        private const float BlastRim = 0.03f;
        private const float BlastFill = 0.35f;
        private const int StarResolution = 128;
        private const int StarPoints = 8;
        private const float StarInner = 0.33f;

        // У скільки разів світні спрайти яскравіші за свій колір: усе понад поріг Bloom дає ореол.
        private const float GlowStrength = 2f;


        private readonly SpritePainter _painter = new SpritePainter();
        private Material _glow;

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
            BlastDisc = Create("BlastDisc", (u, v) =>
            {
                var inside = 0.5f - Mathf.Sqrt(u * u + v * v);
                if (inside < 0f)
                    return 0f;
                return inside < BlastRim ? 1f : BlastFill;
            }, RangeResolution);
            Target = Create("Target", (u, v) =>
            {
                var radius = Mathf.Sqrt(u * u + v * v);
                return Mathf.Max(Edge(0.5f - radius) * Edge(radius - 0.34f), Edge(0.18f - radius));
            });
            Hourglass = Create("Hourglass", (u, v) => Edge(Mathf.Abs(v) * 0.95f + 0.04f - Mathf.Abs(u)));
            Cross = Create("Cross", (u, v) => Mathf.Min(Mathf.Abs(u), Mathf.Abs(v)) <= 0.2f ? 1f : 0f);
            Triangle = Create("Triangle", (u, v) => Edge(Mathf.Min(v + 0.43f, (0.5f - v) * 0.48f - Mathf.Abs(u) * 0.88f)));
            Hexagon = Create("Hexagon", (u, v) =>
                Edge(0.43f - Mathf.Max(Mathf.Abs(u), Mathf.Abs(u) * 0.5f + Mathf.Abs(v) * 0.866f)));
            Star = Create("Star", (u, v) =>
            {
                var turn = Mathf.Repeat(Mathf.Atan2(v, u) / (2f * Mathf.PI) * StarPoints, 1f);
                var tip = Mathf.Abs(turn - 0.5f) * 2f;
                return Edge(Mathf.Lerp(StarInner, 0.5f, tip) - Mathf.Sqrt(u * u + v * v));
            }, StarResolution);
        }

        /// <summary>
        /// Матеріал неонових спрайтів поля. Яскравість більша за одиницю, тому Bloom торкається
        /// саме їх, а клітинки й інтерфейс лишаються чіткими.
        /// </summary>
        public Material Glow
        {
            get
            {
                if (_glow == null)
                {
                    var probe = new GameObject("Glow") { hideFlags = HideFlags.HideAndDontSave };
                    _glow = new Material(probe.AddComponent<SpriteRenderer>().sharedMaterial)
                    {
                        name = "Glow",
                        hideFlags = HideFlags.DontSave,
                        // Unity переводить колір матеріалу в лінійний простір, тому множник задаємо в гаммі.
                        color = new Color(GlowStrength, GlowStrength, GlowStrength, 1f).gamma,
                    };
                    Object.Destroy(probe);
                }
                return _glow;
            }
        }

        public Sprite Square { get; }
        public Sprite Circle { get; }
        public Sprite Diamond { get; }
        public Sprite Frame { get; }

        /// <summary>Напівпрозоре коло з яскравою межею; деталізоване, бо його сильно збільшують.</summary>
        public Sprite RangeDisc { get; }

        /// <summary>Коло вибуху Імпульсу: товста межа й помітна заливка.</summary>
        public Sprite BlastDisc { get; }

        /// <summary>Кільце з точкою в центрі — силует Імпульсу.</summary>
        public Sprite Target { get; }

        public Sprite Triangle { get; }
        public Sprite Hexagon { get; }

        /// <summary>Восьмикутна зірка — силует боса.</summary>
        public Sprite Star { get; }

        /// <summary>Пісочний годинник — силует Лага.</summary>
        public Sprite Hourglass { get; }

        /// <summary>Товстий хрест — силует Майнера.</summary>
        public Sprite Cross { get; }

        /// <summary>Фінальний спрайт вежі з конфіга, а поки його немає — силует її типу.</summary>
        public Sprite ForTower(TowerConfig config) =>
            config.Sprite != null ? config.Sprite : SilhouetteOf(config.Kind);

        // Типи веж мають різнитися і без кольору.
        private Sprite SilhouetteOf(TowerKind kind)
        {
            switch (kind)
            {
                case TowerKind.Laser: return Square;
                case TowerKind.Impulse: return Target;
                case TowerKind.Lag: return Hourglass;
                case TowerKind.Miner: return Cross;
                default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "Невідома вежа");
            }
        }

        public void Dispose()
        {
            _painter.Dispose();
            if (_glow != null)
                Object.Destroy(_glow);
        }

        /// <summary>Фінальний спрайт ворога з конфіга, а поки його немає — силует його типу.</summary>
        public Sprite ForEnemy(EnemyConfig config) =>
            config.Sprite != null ? config.Sprite : SilhouetteOf(config.Kind);

        // Типи ворогів теж мають різнитися без кольору.
        private Sprite SilhouetteOf(EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.Bit: return Circle;
                case EnemyKind.Jumper: return Triangle;
                case EnemyKind.Shield: return Hexagon;
                case EnemyKind.Swarm: return Diamond;
                case EnemyKind.Boss: return Star;
                default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "Невідомий ворог");
            }
        }

        // Альфа з м'яким краєм завширшки в один піксель.
        private static float Edge(float signedDistance) => Mathf.Clamp01(signedDistance * Resolution + 0.5f);

        private Sprite Create(string name, Func<float, float, float> alpha, int resolution = Resolution) =>
            _painter.Paint(name, alpha, resolution, resolution);
    }
}
