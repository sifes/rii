using System;

namespace Rii.Economy
{
    /// <summary>Золото гравця (GDD: «Економіка»).</summary>
    public sealed class Wallet
    {
        public Wallet(int startGold)
        {
            RequireNonNegative(startGold, nameof(startGold));
            Gold = startGold;
        }

        /// <summary>Нова сума золота після кожної зміни.</summary>
        public event Action<int> Changed;

        public int Gold { get; private set; }

        /// <summary>Усе зароблене за рівень, без стартового золота.</summary>
        public int TotalEarned { get; private set; }

        public int TotalSpent { get; private set; }

        public bool CanAfford(int amount)
        {
            RequireNonNegative(amount, nameof(amount));
            return Gold >= amount;
        }

        /// <returns>false, якщо золота не вистачає; тоді сума не змінюється.</returns>
        public bool TrySpend(int amount)
        {
            if (!CanAfford(amount))
                return false;

            Gold -= amount;
            TotalSpent += amount;
            Changed?.Invoke(Gold);
            return true;
        }

        public void Add(int amount)
        {
            RequireNonNegative(amount, nameof(amount));
            Gold += amount;
            TotalEarned += amount;
            Changed?.Invoke(Gold);
        }

        /// <summary>Повертає витрачене, наприклад за продану вежу. Це не заробіток.</summary>
        public void Refund(int amount)
        {
            RequireNonNegative(amount, nameof(amount));
            Gold += amount;
            TotalSpent -= amount;
            Changed?.Invoke(Gold);
        }

        private static void RequireNonNegative(int amount, string name)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(name, amount, "Сума не може бути від'ємною");
        }
    }
}
