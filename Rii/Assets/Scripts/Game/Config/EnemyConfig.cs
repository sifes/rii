using System;
using Rii.Waves;
using UnityEngine;

namespace Rii.Game.Config
{
    /// <summary>
    /// Параметри ворога. Значення за замовчуванням — Біт з GDD.
    /// </summary>
    [CreateAssetMenu(menuName = "Rii/Ворог", fileName = "Enemy")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [SerializeField] private EnemyKind kind = EnemyKind.Bit;
        [SerializeField] private string displayName = "Біт";

        [Header("Бій")]
        [SerializeField, Min(1)] private float health = 30f;
        [SerializeField, Min(0.01f)] private float speed = 2f;
        [SerializeField, Min(0)] private int coreDamage = 1;

        [Header("Стійкість: частка шкоди від однієї вежі та сповільнення, яку ворог ігнорує")]
        [SerializeField] private TowerKind resistTo = TowerKind.Laser;
        [SerializeField, Range(0, 1)] private float resistance;
        [SerializeField, Range(0, 1)] private float lagResistance;

        [Header("Економіка")]
        [SerializeField, Min(0)] private int reward = 5;
        [SerializeField, Min(1)] private int budgetCost = 10;

        [Header("Група: скільки ворогів дає одна покупка та інтервал між ними, с")]
        [SerializeField, Min(1)] private int groupSize = 1;
        [SerializeField, Min(0)] private float groupInterval;

        [Header("Навігація")]
        [SerializeField, Min(0)] private float dangerWeight = 0.5f;

        [Header("Вигляд")]
        [SerializeField, Range(0.1f, 1)] private float visualSize = 0.45f;
        [SerializeField] private Sprite sprite;

        public EnemyKind Kind => kind;

        /// <summary>Назва ворога, яку бачить гравець.</summary>
        public string DisplayName => displayName;

        public float Health => health;

        /// <summary>Швидкість у клітинках за секунду.</summary>
        public float Speed => speed;

        /// <summary>Скільки життів Ядра забирає, коли дійде.</summary>
        public int CoreDamage => coreDamage;

        /// <summary>Частка сповільнення, яку ворог ігнорує: 0,5 — Лаг діє вдвічі слабше.</summary>
        public float LagResistance => lagResistance;

        public int Reward => reward;

        /// <summary>Ціна однієї покупки в бюджеті хвилі: ворога або цілої групи.</summary>
        public int BudgetCost => budgetCost;

        public int GroupSize => groupSize;
        public float GroupInterval => groupInterval;

        /// <summary>Коефіцієнт α: наскільки ворог уникає небезпечних клітинок.</summary>
        public float DangerWeight => dangerWeight;

        /// <summary>Розмір на полі в клітинках.</summary>
        public float VisualSize => visualSize;

        /// <summary>Фінальний спрайт; null — тимчасова фігура з коду.</summary>
        public Sprite Sprite => sprite;

        public EnemyPrice Price => new EnemyPrice(budgetCost, groupSize, groupInterval);

        /// <summary>Яка частка шкоди цієї вежі доходить до ворога.</summary>
        public float DamageTaken(TowerKind source) => source == resistTo ? 1f - resistance : 1f;

        /// <summary>Новий конфіг із числами з таблиці «Вороги» GDD.</summary>
        public static EnemyConfig CreateDefault(EnemyKind kind)
        {
            var config = CreateInstance<EnemyConfig>();
            config.kind = kind;
            switch (kind)
            {
                case EnemyKind.Bit:
                    break;
                case EnemyKind.Jumper:
                    config.SetBase("Стрибун", health: 20f, speed: 3.5f, reward: 6, budgetCost: 12, dangerWeight: 0f);
                    config.visualSize = 0.5f;
                    break;
                case EnemyKind.Shield:
                    config.SetBase("Щит", health: 90f, speed: 1.5f, reward: 12, budgetCost: 30, dangerWeight: 0.3f);
                    config.resistTo = TowerKind.Laser;
                    config.resistance = 0.7f;
                    config.visualSize = 0.6f;
                    break;
                case EnemyKind.Swarm:
                    config.SetBase("Рійок", health: 8f, speed: 2.5f, reward: 2, budgetCost: 24, dangerWeight: 0.5f);
                    config.groupSize = 8;
                    config.groupInterval = 0.15f;
                    config.visualSize = 0.3f;
                    break;
                case EnemyKind.Boss:
                    config.SetBase("Ядро-бос", health: 1500f, speed: 1f, reward: 100, budgetCost: 400, dangerWeight: 0f);
                    config.coreDamage = 5;
                    config.lagResistance = 0.5f;
                    config.visualSize = 0.95f;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, "Невідомий ворог");
            }
            return config;
        }

        private void SetBase(string displayName, float health, float speed, int reward, int budgetCost, float dangerWeight)
        {
            this.displayName = displayName;
            this.health = health;
            this.speed = speed;
            this.reward = reward;
            this.budgetCost = budgetCost;
            this.dangerWeight = dangerWeight;
        }
    }
}
