using System;
using Rii.Economy;
using UnityEngine;

namespace Rii.Game.Config
{
    /// <summary>
    /// Параметри вежі. Значення за замовчуванням — Лазер рівня 1 з GDD.
    /// Поля, які вежі не потрібні, дорівнюють нулю.
    /// </summary>
    [CreateAssetMenu(menuName = "Rii/Вежа", fileName = "Tower")]
    public sealed class TowerConfig : ScriptableObject
    {
        [SerializeField] private TowerKind kind = TowerKind.Laser;
        [SerializeField] private string displayName = "Лазер";
        [SerializeField] private string role = "Промінь в одну ціль";
        [SerializeField, Min(0)] private int cost = 100;

        [Header("Бій")]
        [SerializeField, Min(0)] private float damage = 10f;
        [SerializeField, Min(0)] private float shotsPerSecond = 2f;
        [SerializeField, Min(0)] private float range = 3f;

        [Header("Імпульс: радіус вибуху, клітинок")]
        [SerializeField, Min(0)] private float blastRadius;

        [Header("Лаг: частка швидкості, яку він забирає, і час, с")]
        [SerializeField, Range(0, 1)] private float slow;
        [SerializeField, Min(0)] private float slowSeconds;

        [Header("Майнер: золото за такт і тривалість такту, с")]
        [SerializeField, Min(0)] private int income;
        [SerializeField, Min(0)] private float incomeInterval;

        [Header("Покращення і продаж, відсотки")]
        [Tooltip("Скільки додає кожен рівень до головного параметра: шкоди, сповільнення або доходу")]
        [SerializeField, Min(0)] private int upgradeGainPercent = 40;
        [SerializeField, Min(0)] private int level2PricePercent = 75;
        [SerializeField, Min(0)] private int level3PricePercent = 100;
        [SerializeField, Range(0, 100)] private int refundPercent = 70;

        [Header("Вигляд")]
        [SerializeField] private Sprite sprite;

        public TowerKind Kind => kind;

        /// <summary>Назва вежі, яку бачить гравець.</summary>
        public string DisplayName => displayName;

        /// <summary>Що робить вежа, одним рядком для картки магазину.</summary>
        public string Role => role;

        public int Cost => cost;
        public float Damage => damage;
        public float ShotsPerSecond => shotsPerSecond;

        /// <summary>Дальність у клітинках від центру вежі.</summary>
        public float Range => range;

        /// <summary>Радіус вибуху навколо цілі в клітинках.</summary>
        public float BlastRadius => blastRadius;

        /// <summary>Частка швидкості, яку втрачає ворог: 0,5 — удвічі повільніше.</summary>
        public float Slow => slow;

        public float SlowSeconds => slowSeconds;
        public int Income => income;
        public float IncomeInterval => incomeInterval;

        public UpgradeRules Upgrades =>
            new UpgradeRules(upgradeGainPercent, level2PricePercent, level3PricePercent, refundPercent);

        /// <summary>
        /// Сила вежі на рівні від 1 до 3. Кожен рівень додає сталу частку базового значення:
        /// росте той параметр, який у вежі є.
        /// </summary>
        public TowerStats At(int level)
        {
            if (level < 1 || level > TowerLevel.Max)
                throw new ArgumentOutOfRangeException(nameof(level), level, "Рівень вежі має бути від 1 до 3");

            var percent = 100 + upgradeGainPercent * (level - 1);
            return new TowerStats(damage * percent / 100f, shotsPerSecond, Mathf.Min(1f, slow * percent / 100f),
                income * percent / 100);
        }

        /// <summary>Фінальний спрайт; null — тимчасова фігура з коду.</summary>
        public Sprite Sprite => sprite;

        /// <summary>Новий конфіг із числами з таблиці «Вежі» GDD.</summary>
        public static TowerConfig CreateDefault(TowerKind kind)
        {
            var config = CreateInstance<TowerConfig>();
            config.kind = kind;
            switch (kind)
            {
                case TowerKind.Laser:
                    break;
                case TowerKind.Impulse:
                    config.SetBase("Імпульс", "Вибух по групі", cost: 150, damage: 30f, shotsPerSecond: 0.5f, range: 2.5f);
                    config.blastRadius = 1.5f;
                    break;
                case TowerKind.Lag:
                    config.SetBase("Лаг", "Сповільнює поруч", cost: 120, damage: 0f, shotsPerSecond: 0.5f, range: 2.5f);
                    config.slow = 0.5f;
                    config.slowSeconds = 1.5f;
                    break;
                case TowerKind.Miner:
                    config.SetBase("Майнер", "Приносить золото", cost: 150, damage: 0f, shotsPerSecond: 0f, range: 0f);
                    config.income = 15;
                    config.incomeInterval = 5f;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Невідома вежа");
            }
            return config;
        }

        private void SetBase(string displayName, string role, int cost, float damage, float shotsPerSecond, float range)
        {
            this.displayName = displayName;
            this.role = role;
            this.cost = cost;
            this.damage = damage;
            this.shotsPerSecond = shotsPerSecond;
            this.range = range;
        }
    }
}
