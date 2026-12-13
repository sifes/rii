using System;

namespace Rii.Waves
{
    /// <summary>Рівень складності, який вибирає гравець.</summary>
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
    }

    public static class DifficultyRules
    {
        /// <summary>Стартове k з GDD: у скільки разів бюджет хвилі відрізняється від базового.</summary>
        public static float StartFactor(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return 0.85f;
                case Difficulty.Normal: return 1f;
                case Difficulty.Hard: return 1.15f;
                default: throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, "Невідома складність");
            }
        }
    }
}
