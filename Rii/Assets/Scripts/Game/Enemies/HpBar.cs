using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Enemies
{
    /// <summary>Смужка HP над ворогом; зменшується справа наліво.</summary>
    public sealed class HpBar : MonoBehaviour
    {
        private const float Width = 0.6f;
        private const float Height = 0.08f;
        private const float OffsetY = 0.36f;

        private Transform _fill;

        /// <summary>Заповнена частка від 0 до 1.</summary>
        public float Fraction { get; private set; }

        public void Init(ShapeFactory shapes)
        {
            transform.localPosition = new Vector3(0f, OffsetY);

            var back = SpriteObjects.Create(transform, "Back", shapes.Square, Palette.HealthBack,
                SortingOrders.HpBarBack, Vector2.zero, 1f);
            back.transform.localScale = new Vector3(Width, Height, 1f);

            _fill = SpriteObjects.Create(transform, "Fill", shapes.Square, Palette.HealthFill,
                SortingOrders.HpBarFill, Vector2.zero, 1f).transform;
            SetFraction(1f);
        }

        public void SetFraction(float fraction)
        {
            Fraction = Mathf.Clamp01(fraction);
            _fill.localScale = new Vector3(Width * Fraction, Height, 1f);
            _fill.localPosition = new Vector3(Width * (Fraction - 1f) * 0.5f, 0f);
        }
    }
}
