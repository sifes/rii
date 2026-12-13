using System;

namespace Rii.Waves
{
    /// <summary>Чого Рій хоче від хвилі: у скільки разів змінити бюджет і кого додати у відповідь на вежі.</summary>
    public readonly struct WaveDemand
    {
        /// <param name="counter">Ворог для контрпіку; null — звичайний склад.</param>
        /// <param name="counterPercent">Яку частину бюджету витратити на контрпік, %.</param>
        public WaveDemand(float factor, EnemyKind? counter = null, int counterPercent = 0)
        {
            if (!(factor > 0f))
                throw new ArgumentOutOfRangeException(nameof(factor), factor, "Множник має бути більшим за нуль");
            if (counterPercent < 0 || counterPercent > 100)
                throw new ArgumentOutOfRangeException(nameof(counterPercent), counterPercent, "Відсоток має бути від 0 до 100");

            Factor = factor;
            Counter = counter;
            CounterPercent = counterPercent;
        }

        /// <summary>Множник бюджету k.</summary>
        public float Factor { get; }

        public EnemyKind? Counter { get; }
        public int CounterPercent { get; }
    }
}
