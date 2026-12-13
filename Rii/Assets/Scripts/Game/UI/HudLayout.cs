using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>
    /// Розміри панелей рівня з макета docs/mockups/etap-2.pen. Одиниця — піксель макета 1280×720;
    /// в іншому вікні все масштабується разом, а зайве місце дістається полю.
    /// </summary>
    public static class HudLayout
    {
        public const float ReferenceWidth = 1280f;
        public const float ReferenceHeight = 720f;

        public const float TopBar = 56f;
        public const float BottomBar = 120f;
        public const float SidePanel = 256f;
        public const float ScreenMargin = 32f;

        /// <summary>Скільки пікселів вікна припадає на піксель макета.</summary>
        public static float ScaleFor(float width, float height) =>
            Mathf.Min(width / ReferenceWidth, height / ReferenceHeight);
    }
}
