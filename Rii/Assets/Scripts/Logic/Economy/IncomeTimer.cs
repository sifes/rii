using System;

namespace Rii.Economy
{
    /// <summary>Рахує такти пасивного доходу (GDD: «Майнер»).</summary>
    public sealed class IncomeTimer
    {
        // Похибка додавання часток секунди не має затримувати виплату на кадр.
        private const float Epsilon = 1e-4f;

        private readonly float _interval;
        private float _elapsed;

        public IncomeTimer(float interval)
        {
            if (!(interval > 0f))
                throw new ArgumentOutOfRangeException(nameof(interval), interval, "Такт має бути більшим за нуль");
            _interval = interval;
        }

        /// <returns>Скільки виплат настало за цей час.</returns>
        public int Tick(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || deltaTime < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, "Час не може йти назад");

            _elapsed += deltaTime;
            var payouts = 0;
            while (_elapsed >= _interval - Epsilon)
            {
                _elapsed -= _interval;
                payouts++;
            }
            return payouts;
        }
    }
}
