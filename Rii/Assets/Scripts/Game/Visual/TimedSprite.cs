using UnityEngine;

namespace Rii.Game.Visual
{
    /// <summary>Спрайт, який показують на короткий час: промінь, вибух, спалах.</summary>
    public sealed class TimedSprite
    {
        private readonly SpriteRenderer _renderer;
        private float _left;

        public TimedSprite(SpriteRenderer renderer)
        {
            _renderer = renderer;
            Hide();
        }

        public bool IsVisible => _renderer.enabled;
        public Transform Transform => _renderer.transform;

        public void Show(float seconds)
        {
            _left = seconds;
            _renderer.enabled = true;
        }

        public void Tick(float deltaTime)
        {
            _left -= deltaTime;
            if (_left <= 0f)
                Hide();
        }

        public void Hide()
        {
            _left = 0f;
            // Під час вивантаження сцени спрайт може зникнути раніше за вежу.
            if (_renderer != null)
                _renderer.enabled = false;
        }
    }
}
