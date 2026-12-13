using System;

namespace Rii.Economy
{
    /// <summary>Статистика рівня для екрана результату. Рахує сама, слухаючи події гри.</summary>
    public sealed class SessionStats
    {
        private readonly DamageTally _damage = new DamageTally();

        public SessionStats(GameEvents events)
        {
            if (events == null)
                throw new ArgumentNullException(nameof(events));

            events.EnemyKilled += _ => Kills++;
            events.EnemyDamaged += damage => _damage.Add(damage.Source, damage.Amount);
        }

        public int Kills { get; private set; }

        /// <summary>Тип вежі, що завдав найбільше шкоди, або null, якщо шкоди ще не було.</summary>
        public TowerKind? BestTower => _damage.Leader;

        public float DamageBy(TowerKind kind) => _damage.By(kind);
    }
}
