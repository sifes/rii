namespace Rii.Adaptation
{
    /// <summary>Підсумок хвилі, за яким Директор оцінює гравця.</summary>
    public sealed class WaveReport
    {
        public int Wave { get; set; }

        /// <summary>Життя, втрачені за хвилю: L у GDD.</summary>
        public int LivesLost { get; set; }

        public int LivesLeft { get; set; }
        public int MaxLives { get; set; }

        /// <summary>Сумарна шкода за секунду всіх веж на кінець хвилі.</summary>
        public float TowerDps { get; set; }

        /// <summary>Секунди від початку атаки, поки не вибув останній ворог.</summary>
        public float Duration { get; set; }

        /// <summary>Сумарне HP усіх ворогів хвилі.</summary>
        public float WaveHealth { get; set; }

        /// <summary>Вежа, що завдала найбільше шкоди за хвилю; null, якщо шкоди не було.</summary>
        public TowerKind? MainTower { get; set; }

        /// <summary>Частка шкоди цієї вежі, від 0 до 1.</summary>
        public float MainTowerShare { get; set; }

        /// <summary>Запас оборони: M = DPS веж × тривалість ÷ HP хвилі.</summary>
        public float Margin => WaveHealth > 0f ? TowerDps * Duration / WaveHealth : 0f;
    }
}
