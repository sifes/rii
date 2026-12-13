using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Розміщення елементів у пікселях макета, де y росте вниз.</summary>
    public static class RectTransformExtensions
    {
        /// <summary>Розтягує на всього батька з відступами від його країв.</summary>
        public static T Stretch<T>(this T item, float left = 0f, float top = 0f, float right = 0f, float bottom = 0f)
            where T : Component
        {
            var rect = (RectTransform)item.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
            return item;
        }

        /// <summary>
        /// Ставить прямокутник від кута батька: anchor (0, 1) — лівий верхній, (1, 0) — правий нижній.
        /// Відступи x і y рахуються всередину батька.
        /// </summary>
        public static T Place<T>(this T item, Vector2 anchor, float x, float y, float width, float height)
            where T : Component
        {
            var rect = (RectTransform)item.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(anchor.x > 0.5f ? -x : x, anchor.y > 0.5f ? -y : y);
            return item;
        }

        /// <summary>Смуга на всю ширину батька заввишки height, за y від його верху.</summary>
        public static T PlaceRow<T>(this T item, float y, float height, float left = 0f, float right = 0f)
            where T : Component
        {
            var rect = (RectTransform)item.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, -y - height);
            rect.offsetMax = new Vector2(-right, -y);
            return item;
        }
    }
}
