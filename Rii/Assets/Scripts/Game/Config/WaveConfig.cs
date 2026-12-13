using Rii.Waves;
using UnityEngine;

namespace Rii.Game.Config
{
    /// <summary>Хвилі рівня. Значення за замовчуванням — з GDD.</summary>
    [CreateAssetMenu(menuName = "Rii/Хвилі", fileName = "Waves")]
    public sealed class WaveConfig : ScriptableObject
    {
        [SerializeField, Min(1)] private int totalWaves = 15;

        [Header("Час, с")]
        [SerializeField, Min(0.01f)] private float buildTime = 20f;
        [SerializeField, Min(0.01f)] private float spawnInterval = 0.8f;

        [Header("Золото")]
        [SerializeField, Min(0)] private int waveClearBonus = 25;

        [Header("Бюджет загрози: базовий + приріст × (хвиля − 1)")]
        [SerializeField, Min(0)] private int baseBudget = 100;
        [SerializeField, Min(0)] private int budgetPerWave = 40;

        public WaveRules ToRules() =>
            new WaveRules(totalWaves, buildTime, spawnInterval, waveClearBonus, baseBudget, budgetPerWave);
    }
}
