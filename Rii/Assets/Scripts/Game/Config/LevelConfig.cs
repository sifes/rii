using System;
using Rii.Waves;
using UnityEngine;

namespace Rii.Game.Config
{
    /// <summary>
    /// Параметри рівня: поле, вхід Рою, Ядро і стартові ресурси.
    /// Значення за замовчуванням — рівень 1 «Шлюз» з GDD.
    /// </summary>
    [CreateAssetMenu(menuName = "Rii/Рівень", fileName = "Level")]
    public sealed class LevelConfig : ScriptableObject
    {
        [Header("Поле")]
        [SerializeField, Min(2)] private int width = 16;
        [SerializeField, Min(2)] private int height = 9;
        [SerializeField] private Vector2Int entrance = new Vector2Int(0, 4);
        [SerializeField] private Vector2Int core = new Vector2Int(15, 4);

        [Header("Старт рівня")]
        [Tooltip("Що складніша гра, то менше золота: більше ворогів і так приносять більше нагород")]
        [SerializeField, Min(0)] private int startGoldEasy = 500;
        [SerializeField, Min(0)] private int startGoldNormal = 350;
        [SerializeField, Min(0)] private int startGoldHard = 300;
        [SerializeField, Min(1)] private int coreLives = 20;

        public int Width => width;
        public int Height => height;
        public Vector2Int Entrance => entrance;
        public Vector2Int Core => core;
        public int CoreLives => coreLives;

        public int StartGoldFor(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return startGoldEasy;
                case Difficulty.Normal: return startGoldNormal;
                case Difficulty.Hard: return startGoldHard;
                default: throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, "Невідома складність");
            }
        }
    }
}
