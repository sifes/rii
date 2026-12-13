using System;
using System.Collections.Generic;
using System.Linq;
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

        [Header("Склад хвиль: решта бюджету йде на Бітів")]
        [SerializeField] private Share[] mix =
        {
            new Share { kind = EnemyKind.Shield, fromWave = 4, sharePercent = 30 },
            new Share { kind = EnemyKind.Jumper, fromWave = 5, sharePercent = 20 },
            new Share { kind = EnemyKind.Swarm, fromWave = 6, sharePercent = 20 },
        };
        [Tooltip("0 — боса немає")]
        [SerializeField, Min(0)] private int bossWave = 15;

        public int BossWave => bossWave;

        public IReadOnlyList<MixShare> Mix =>
            mix.Select(share => new MixShare(share.kind, share.fromWave, share.sharePercent)).ToArray();

        public WaveRules ToRules() =>
            new WaveRules(totalWaves, buildTime, spawnInterval, waveClearBonus, baseBudget, budgetPerWave);

        [Serializable]
        private struct Share
        {
            public EnemyKind kind;
            [Min(1)] public int fromWave;
            [Range(0, 100)] public int sharePercent;
        }
    }
}
