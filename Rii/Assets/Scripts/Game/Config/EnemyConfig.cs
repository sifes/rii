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

        [Header("Бій")]
        [SerializeField, Min(1)] private float health = 30f;
        [SerializeField, Min(0.01f)] private float speed = 2f;
        [SerializeField, Min(0)] private int coreDamage = 1;

        [Header("Економіка")]
        [SerializeField, Min(0)] private int reward = 5;
        [SerializeField, Min(1)] private int budgetCost = 10;

        [Header("Навігація")]
        [SerializeField, Min(0)] private float dangerWeight = 1f;

        [Header("Вигляд")]
        [SerializeField] private Sprite sprite;

        public EnemyKind Kind => kind;
        public float Health => health;

        /// <summary>Швидкість у клітинках за секунду.</summary>
        public float Speed => speed;

        /// <summary>Скільки життів Ядра забирає, коли дійде.</summary>
        public int CoreDamage => coreDamage;

        public int Reward => reward;

        /// <summary>Ціна в бюджеті хвилі.</summary>
        public int BudgetCost => budgetCost;

        /// <summary>Коефіцієнт α: наскільки ворог уникає небезпечних клітинок.</summary>
        public float DangerWeight => dangerWeight;

        /// <summary>Фінальний спрайт; null — тимчасова фігура з коду.</summary>
        public Sprite Sprite => sprite;
    }
}
