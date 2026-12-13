using UnityEngine;

namespace Rii.Game.Config
{
    /// <summary>
    /// Параметри вежі. Значення за замовчуванням — Лазер рівня 1 з GDD.
    /// </summary>
    [CreateAssetMenu(menuName = "Rii/Вежа", fileName = "Tower")]
    public sealed class TowerConfig : ScriptableObject
    {
        [SerializeField] private TowerKind kind = TowerKind.Laser;
        [SerializeField, Min(0)] private int cost = 100;

        [Header("Бій")]
        [SerializeField, Min(0)] private float damage = 10f;
        [SerializeField, Min(0.01f)] private float shotsPerSecond = 2f;
        [SerializeField, Min(0)] private float range = 3f;

        [Header("Вигляд")]
        [SerializeField] private Sprite sprite;

        public TowerKind Kind => kind;
        public int Cost => cost;
        public float Damage => damage;
        public float ShotsPerSecond => shotsPerSecond;

        /// <summary>Дальність у клітинках від центру вежі.</summary>
        public float Range => range;

        /// <summary>Фінальний спрайт; null — тимчасова фігура з коду.</summary>
        public Sprite Sprite => sprite;
    }
}
