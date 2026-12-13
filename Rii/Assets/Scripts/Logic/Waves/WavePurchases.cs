using System.Collections.Generic;

namespace Rii.Waves
{
    /// <summary>Що Рій купує на бюджет хвилі. Група Рійків — одна покупка.</summary>
    public sealed class WavePurchases
    {
        private readonly Dictionary<EnemyKind, int> _counts = new Dictionary<EnemyKind, int>();

        public WavePurchases(int budget)
        {
            Budget = budget;
        }

        public int Budget { get; }

        /// <summary>Скільки покупок додав контрпік понад звичайний склад.</summary>
        public int CounterCount { get; private set; }

        /// <summary>Лише типи, яких куплено хоча б одного.</summary>
        public IReadOnlyDictionary<EnemyKind, int> Counts => _counts;

        public int CountOf(EnemyKind kind) => _counts.TryGetValue(kind, out var count) ? count : 0;

        internal void Add(EnemyKind kind, int count)
        {
            if (count > 0)
                _counts[kind] = CountOf(kind) + count;
        }

        internal void AddCounter(EnemyKind kind, int count)
        {
            Add(kind, count);
            CounterCount = count;
        }
    }
}
