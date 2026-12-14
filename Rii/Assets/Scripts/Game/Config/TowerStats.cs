namespace Rii.Game.Config
{
    /// <summary>Сила вежі на певному рівні: те, що змінює покращення.</summary>
    public readonly struct TowerStats
    {
        public TowerStats(float damage, float shotsPerSecond, float slow, int income)
        {
            Damage = damage;
            ShotsPerSecond = shotsPerSecond;
            Slow = slow;
            Income = income;
        }

        public float Damage { get; }
        public float ShotsPerSecond { get; }

        /// <summary>Частка швидкості, яку втрачає ворог.</summary>
        public float Slow { get; }

        /// <summary>Золото за один такт Майнера.</summary>
        public int Income { get; }

        /// <summary>Шкода за секунду по одній цілі.</summary>
        public float DamagePerSecond => Damage * ShotsPerSecond;
    }
}
