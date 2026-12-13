using System;

namespace Rii.Economy
{
    /// <summary>Скільки шкоди завдав кожен тип вежі.</summary>
    public sealed class DamageTally
    {
        private static readonly TowerKind[] Kinds = (TowerKind[])Enum.GetValues(typeof(TowerKind));

        private readonly float[] _damage = new float[Kinds.Length];

        public float Total { get; private set; }

        /// <summary>
        /// Тип вежі, що завдав найбільше шкоди; за рівної — раніший у <see cref="TowerKind"/>.
        /// null, якщо шкоди ще не було.
        /// </summary>
        public TowerKind? Leader
        {
            get
            {
                TowerKind? best = null;
                var most = 0f;
                foreach (var kind in Kinds)
                {
                    if (By(kind) <= most)
                        continue;

                    best = kind;
                    most = By(kind);
                }
                return best;
            }
        }

        public float By(TowerKind kind) => _damage[(int)kind];

        public void Add(TowerKind kind, float amount)
        {
            _damage[(int)kind] += amount;
            Total += amount;
        }
    }
}
