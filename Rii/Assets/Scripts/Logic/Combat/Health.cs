using System;

namespace Rii.Combat
{
    /// <summary>Запас здоров'я ворога.</summary>
    public sealed class Health
    {
        public Health(float max)
        {
            if (float.IsNaN(max) || max <= 0f)
                throw new ArgumentOutOfRangeException(nameof(max), max, "Здоров'я має бути більшим за нуль");

            Max = max;
            Current = max;
        }

        public float Max { get; }
        public float Current { get; private set; }
        public bool IsDead => Current <= 0f;

        /// <returns>
        /// Справді завдана шкода: не більша за залишок здоров'я, а для мертвого — 0.
        /// Тому смертельний удар завжди один, навіть коли стріляють кілька веж одразу.
        /// </returns>
        public float TakeDamage(float amount)
        {
            if (float.IsNaN(amount) || amount < 0f)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Шкода не може бути від'ємною");

            var applied = Math.Min(amount, Current);
            Current -= applied;
            return applied;
        }
    }
}
