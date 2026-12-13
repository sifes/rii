using System;

namespace Rii.Combat
{
    /// <summary>Темп стрільби вежі. На старті вежа готова стріляти.</summary>
    public sealed class FireCooldown
    {
        // Похибка додавання часток секунди не має затримувати постріл на кадр.
        private const float Epsilon = 1e-4f;

        private readonly float _interval;
        private float _remaining;

        public FireCooldown(float shotsPerSecond)
        {
            if (float.IsNaN(shotsPerSecond) || shotsPerSecond <= 0f)
                throw new ArgumentOutOfRangeException(nameof(shotsPerSecond), shotsPerSecond, "Темп має бути більшим за нуль");

            _interval = 1f / shotsPerSecond;
        }

        public bool IsReady => _remaining <= Epsilon;

        public void Tick(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || deltaTime < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, "Час не може йти назад");

            // Запізнення в межах одного кадру переноситься на наступний постріл, щоб темп
            // не залежав від частоти кадрів. За простій без цілі постріли не накопичуються.
            _remaining = Math.Max(_remaining - deltaTime, -Math.Min(deltaTime, _interval));
        }

        /// <summary>Постріл зроблено: вежа чекає до наступного.</summary>
        public void Consume()
        {
            if (!IsReady)
                throw new InvalidOperationException("Вежа ще не готова стріляти");

            _remaining += _interval;
        }
    }
}
