using System;

namespace Rii.Economy
{
    /// <summary>Статистика рівня для екрана результату. Рахує сама, слухаючи події гри.</summary>
    public sealed class SessionStats
    {
        private static readonly TowerKind[] Kinds = (TowerKind[])Enum.GetValues(typeof(TowerKind));

        private readonly float[] _damage = new float[Kinds.Length];

        public SessionStats(GameEvents events)
        {
            if (events == null)
                throw new ArgumentNullException(nameof(events));

            events.EnemyKilled += _ => Kills++;
            events.EnemyDamaged += damage => _damage[(int)damage.Source] += damage.Amount;
        }

        public int Kills { get; private set; }

        /// <summary>
        /// Тип вежі, що завдав найбільше шкоди; за рівної — раніший у <see cref="TowerKind"/>.
        /// null, якщо шкоди ще не було.
        /// </summary>
        public TowerKind? BestTower
        {
            get
            {
                TowerKind? best = null;
                var most = 0f;
                foreach (var kind in Kinds)
                {
                    if (DamageBy(kind) <= most)
                        continue;

                    best = kind;
                    most = DamageBy(kind);
                }
                return best;
            }
        }

        public float DamageBy(TowerKind kind) => _damage[(int)kind];
    }
}
