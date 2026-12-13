using System;

namespace Rii.Economy
{
    /// <summary>Життя Ядра (GDD: «Життя і прогресія»).</summary>
    public sealed class CoreLives
    {
        public CoreLives(int max)
        {
            if (max <= 0)
                throw new ArgumentOutOfRangeException(nameof(max), max, "Ядро має починати хоча б з одним життям");

            Max = max;
            Current = max;
        }

        /// <summary>Нова кількість життів після кожної втрати.</summary>
        public event Action<int> Changed;

        /// <summary>Життя скінчилися. Спрацьовує рівно один раз.</summary>
        public event Action Depleted;

        public int Max { get; }
        public int Current { get; private set; }
        public bool IsDepleted => Current == 0;

        public void Lose(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Втрата не може бути від'ємною");
            if (amount == 0 || IsDepleted)
                return;

            Current = Math.Max(0, Current - amount);
            Changed?.Invoke(Current);
            if (IsDepleted)
                Depleted?.Invoke();
        }
    }
}
