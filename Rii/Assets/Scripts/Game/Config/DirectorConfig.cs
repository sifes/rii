using System;
using System.Linq;
using Rii.Adaptation;
using Rii.Waves;
using UnityEngine;

namespace Rii.Game.Config
{
    /// <summary>Правила Директора. Значення за замовчуванням — з GDD.</summary>
    [CreateAssetMenu(menuName = "Rii/Директор", fileName = "Director")]
    public sealed class DirectorConfig : ScriptableObject
    {
        [Header("Коефіцієнт k: старт і межі за складністю")]
        [SerializeField] private Limits easy = new Limits { start = 0.85f, min = 0.7f, max = 1f };
        [SerializeField] private Limits normal = new Limits { start = 1f, min = 0.85f, max = 1.2f };
        [SerializeField] private Limits hard = new Limits { start = 1.15f, min = 1f, max = 1.4f };

        [Header("Скільки перших хвиль лише збирати дані")]
        [SerializeField, Min(0)] private int learningWaves = 3;

        [Header("Гравець домінує: запас оборони M без втрат")]
        [SerializeField, Min(0.01f)] private float dominatingMargin = 1.5f;
        [SerializeField, Min(1)] private float raise = 1.1f;
        [SerializeField, Min(0)] private int rewardBonusPercent = 10;

        [Header("Гравцю важко: втрачено життів за хвилю")]
        [SerializeField, Min(1)] private int strugglingLives = 3;
        [SerializeField, Range(0.01f, 1)] private float lower = 0.9f;

        [Header("Милосердя: менше цього відсотка життів k не зростає")]
        [SerializeField, Range(0, 100)] private int mercyPercent = 25;

        [Header("Індикатор: на скільки відсотків k має відійти від стартового")]
        [SerializeField, Range(0, 100)] private int moodPercent = 5;

        [Header("Контрпік: понад який відсоток шкоди однієї вежі й скільки бюджету")]
        [SerializeField, Range(0, 100)] private int counterDamagePercent = 60;
        [SerializeField, Range(0, 100)] private int counterBudgetPercent = 30;
        [SerializeField] private Answer[] answers =
        {
            new Answer { tower = TowerKind.Laser, enemy = EnemyKind.Shield },
            new Answer { tower = TowerKind.Impulse, enemy = EnemyKind.Jumper },
        };

        public DirectorRules ToRules() => new DirectorRules(easy.ToRange(), normal.ToRange(), hard.ToRange(),
            learningWaves, dominatingMargin, raise, rewardBonusPercent, strugglingLives, lower, mercyPercent, moodPercent,
            new CounterRules(answers.ToDictionary(answer => answer.tower, answer => answer.enemy),
                counterDamagePercent, counterBudgetPercent));

        [Serializable]
        private struct Limits
        {
            [Min(0.01f)] public float start;
            [Min(0.01f)] public float min;
            [Min(0.01f)] public float max;

            public FactorRange ToRange() => new FactorRange(start, min, max);
        }

        [Serializable]
        private struct Answer
        {
            public TowerKind tower;
            public EnemyKind enemy;
        }
    }
}
