using System;

namespace Rii.Session
{
    /// <summary>Швидкість гри: пауза, звичайна або подвійна (GDD: «Керування»).</summary>
    public sealed class GameSpeed
    {
        private const float Normal = 1f;
        private const float Fast = 2f;

        public event Action Changed;

        public bool IsPaused { get; private set; }
        public bool IsFast { get; private set; }

        /// <summary>Множник часу: 0 на паузі, інакше 1 або 2.</summary>
        public float Scale => IsPaused ? 0f : IsFast ? Fast : Normal;

        public void ToggleFast()
        {
            IsFast = !IsFast;
            Changed?.Invoke();
        }

        /// <summary>Пауза не скидає ×2: після неї гра йде з тією самою швидкістю.</summary>
        public void SetPaused(bool paused)
        {
            if (IsPaused == paused)
                return;

            IsPaused = paused;
            Changed?.Invoke();
        }
    }
}
