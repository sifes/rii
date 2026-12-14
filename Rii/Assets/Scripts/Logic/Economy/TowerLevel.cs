using System;

namespace Rii.Economy
{
    /// <summary>Правила покращення й продажу однієї вежі, усе у відсотках (GDD: «Життя і прогресія»).</summary>
    public readonly struct UpgradeRules
    {
        public UpgradeRules(int gainPercent, int level2PricePercent, int level3PricePercent, int refundPercent)
        {
            GainPercent = RequireNonNegative(gainPercent, nameof(gainPercent));
            Level2PricePercent = RequireNonNegative(level2PricePercent, nameof(level2PricePercent));
            Level3PricePercent = RequireNonNegative(level3PricePercent, nameof(level3PricePercent));
            RefundPercent = RequireNonNegative(refundPercent, nameof(refundPercent));
        }

        /// <summary>Скільки відсотків базового значення додає кожен рівень.</summary>
        public int GainPercent { get; }

        /// <summary>Ціна другого рівня від ціни вежі.</summary>
        public int Level2PricePercent { get; }

        /// <summary>Ціна третього рівня від ціни вежі.</summary>
        public int Level3PricePercent { get; }

        /// <summary>Яку частину вкладеного повертає продаж.</summary>
        public int RefundPercent { get; }

        private static int RequireNonNegative(int value, string name) =>
            value >= 0 ? value : throw new ArgumentOutOfRangeException(name, value, "Відсоток не може бути від'ємним");
    }

    /// <summary>Рівень поставленої вежі та золото, вкладене в неї.</summary>
    public sealed class TowerLevel
    {
        public const int Max = 3;

        private readonly int _price;
        private readonly UpgradeRules _rules;

        public TowerLevel(int price, UpgradeRules rules)
        {
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), price, "Ціна не може бути від'ємною");
            _price = price;
            _rules = rules;
            Invested = price;
        }

        public int Current { get; private set; } = 1;
        public bool IsMax => Current == Max;

        /// <summary>Ціна вежі разом з усіма покращеннями.</summary>
        public int Invested { get; private set; }

        /// <summary>Ціна наступного рівня; дробове золото відкидаємо. На останньому рівні — 0.</summary>
        public int UpgradeCost
        {
            get
            {
                switch (Current)
                {
                    case 1: return _price * _rules.Level2PricePercent / 100;
                    case 2: return _price * _rules.Level3PricePercent / 100;
                    default: return 0;
                }
            }
        }

        /// <summary>Скільки золота поверне продаж.</summary>
        public int Refund => Invested * _rules.RefundPercent / 100;

        public void Upgrade()
        {
            if (IsMax)
                throw new InvalidOperationException("Вежа вже має найвищий рівень");
            Invested += UpgradeCost;
            Current++;
        }
    }
}
