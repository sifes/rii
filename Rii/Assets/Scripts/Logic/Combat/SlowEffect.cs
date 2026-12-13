using System;

namespace Rii.Combat
{
    /// <summary>
    /// Сповільнення ворога на час (GDD: «Лаг»). Кілька сповільнень не додаються:
    /// нове лише поновлює таймер, а діє найсильніше з активних.
    /// </summary>
    public sealed class SlowEffect
    {
        private float _slow;
        private float _left;

        public bool IsActive => _left > 0f;

        /// <param name="slow">Частка швидкості, яку ворог втрачає, від 0 до 1.</param>
        public void Apply(float slow, float seconds)
        {
            if (float.IsNaN(slow) || slow < 0f || slow > 1f)
                throw new ArgumentOutOfRangeException(nameof(slow), slow, "Сповільнення має бути від 0 до 1");
            if (float.IsNaN(seconds) || seconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "Час не може бути від'ємним");

            _slow = IsActive ? Math.Max(_slow, slow) : slow;
            _left = Math.Max(_left, seconds);
        }

        /// <summary>
        /// Просуває таймер і повертає, скільки часу ворог рухався б на повній швидкості,
        /// щоб пройти той самий шлях. Сповільнення може скінчитися посеред кроку.
        /// </summary>
        public float Advance(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || deltaTime < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, "Час не може йти назад");

            var slowed = Math.Min(deltaTime, _left);
            _left -= slowed;
            return deltaTime - slowed * _slow;
        }
    }
}
