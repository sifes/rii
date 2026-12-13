using System;

namespace Rii.Economy
{
    /// <summary>Зірки за рівень залежать від життів, які лишилися в Ядра (GDD: «Життя і прогресія»).</summary>
    public static class StarRating
    {
        public const int Max = 3;

        /// <returns>0 — поразка, 1 — перемога, 2 — лишилося щонайменше 50% життів, 3 — без втрат.</returns>
        public static int For(int lives, int maxLives)
        {
            if (maxLives <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxLives), maxLives, "Ядро має починати хоча б з одним життям");
            if (lives < 0 || lives > maxLives)
                throw new ArgumentOutOfRangeException(nameof(lives), lives, $"Життів має бути від 0 до {maxLives}");

            if (lives == 0)
                return 0;
            if (lives == maxLives)
                return Max;
            return lives * 2 >= maxLives ? 2 : 1;
        }
    }
}
