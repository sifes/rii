using UnityEngine;

namespace Rii.Game.Visual
{
    /// <summary>Створення простих дочірніх об'єктів зі спрайтом.</summary>
    public static class SpriteObjects
    {
        public static SpriteRenderer Create(Transform parent, string name, Sprite sprite, Color color,
            int sortingOrder, Vector2 position, float scale)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = new Vector3(scale, scale, 1f);

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }
    }
}
