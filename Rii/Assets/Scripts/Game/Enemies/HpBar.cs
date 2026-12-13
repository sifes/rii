using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Enemies
{
    /// <summary>Смужка HP над ворогом; зменшується справа наліво.</summary>
    public sealed class HpBar : MonoBehaviour
    {
        // Смужка трохи ширша за ворога й висить одразу над ним.
        private const float WidthToBody = 1.33f;
        private const float Height = 0.08f;
        private const float Gap = 0.135f;

        private Transform _fill;
        private float _width;

        /// <summary>Заповнена частка від 0 до 1.</summary>
        public float Fraction { get; private set; }

        public void Init(ShapeFactory shapes, float bodySize)
        {
            _width = bodySize * WidthToBody;
            transform.localPosition = new Vector3(0f, bodySize * 0.5f + Gap);

            var back = SpriteObjects.Create(transform, "Back", shapes.Square, Palette.HealthBack,
                SortingOrders.HpBarBack, Vector2.zero, 1f);
            back.transform.localScale = new Vector3(_width, Height, 1f);

            _fill = SpriteObjects.Create(transform, "Fill", shapes.Square, Palette.HealthFill,
                SortingOrders.HpBarFill, Vector2.zero, 1f).transform;
            SetFraction(1f);
        }

        public void SetFraction(float fraction)
        {
            Fraction = Mathf.Clamp01(fraction);
            _fill.localScale = new Vector3(_width * Fraction, Height, 1f);
            _fill.localPosition = new Vector3(_width * (Fraction - 1f) * 0.5f, 0f);
        }
    }
}
