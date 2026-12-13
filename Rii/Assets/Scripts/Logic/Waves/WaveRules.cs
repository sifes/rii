using System;

namespace Rii.Waves
{
    /// <summary>Числа хвиль рівня. Значення за замовчуванням — з GDD.</summary>
    public sealed class WaveRules
    {
        public WaveRules(int totalWaves = 15, float buildTime = 20f, float spawnInterval = 0.8f,
            int waveClearBonus = 25, int baseBudget = 100, int budgetPerWave = 40)
        {
            if (totalWaves < 1)
                throw new ArgumentOutOfRangeException(nameof(totalWaves), totalWaves, "Потрібна хоча б одна хвиля");
            if (!(buildTime > 0f))
                throw new ArgumentOutOfRangeException(nameof(buildTime), buildTime, "Час будівництва має бути більшим за нуль");
            if (!(spawnInterval > 0f))
                throw new ArgumentOutOfRangeException(nameof(spawnInterval), spawnInterval, "Інтервал спавну має бути більшим за нуль");
            if (waveClearBonus < 0)
                throw new ArgumentOutOfRangeException(nameof(waveClearBonus), waveClearBonus, "Бонус не може бути від'ємним");
            if (baseBudget < 0)
                throw new ArgumentOutOfRangeException(nameof(baseBudget), baseBudget, "Бюджет не може бути від'ємним");
            if (budgetPerWave < 0)
                throw new ArgumentOutOfRangeException(nameof(budgetPerWave), budgetPerWave, "Приріст бюджету не може бути від'ємним");

            TotalWaves = totalWaves;
            BuildTime = buildTime;
            SpawnInterval = spawnInterval;
            WaveClearBonus = waveClearBonus;
            BaseBudget = baseBudget;
            BudgetPerWave = budgetPerWave;
        }

        public int TotalWaves { get; }

        /// <summary>Тривалість фази будівництва, с.</summary>
        public float BuildTime { get; }

        /// <summary>Час між виходами ворогів, с.</summary>
        public float SpawnInterval { get; }

        /// <summary>Золото за витриману хвилю.</summary>
        public int WaveClearBonus { get; }

        public int BaseBudget { get; }
        public int BudgetPerWave { get; }

        /// <summary>B₀(n) = 100 + 40 × (n − 1).</summary>
        public int BaseBudgetFor(int wave)
        {
            if (wave < 1)
                throw new ArgumentOutOfRangeException(nameof(wave), wave, "Хвилі рахуємо з 1");
            return BaseBudget + BudgetPerWave * (wave - 1);
        }
    }
}
