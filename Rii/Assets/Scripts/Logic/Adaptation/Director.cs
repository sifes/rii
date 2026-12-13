using System;
using System.Collections.Generic;
using Rii.Waves;

namespace Rii.Adaptation
{
    /// <summary>Стан Рою для індикатора: наскільки k відійшло від стартового.</summary>
    public enum SwarmMood
    {
        Calm,
        Adapting,
        Pressing,
    }

    /// <summary>
    /// Директор (GDD: «Адаптивний Рій»): після кожної хвилі вирішує, наскільки сильною
    /// буде наступна. Випадковості немає: однакові підсумки завжди дають однакові рішення.
    /// </summary>
    public sealed class Director
    {
        // k накопичує похибку множення, а рівно 5% — це ще «Адаптація».
        private const float Epsilon = 1e-4f;

        private readonly DirectorRules _rules;
        private readonly FactorRange _range;
        private readonly List<float> _factorByWave = new List<float>();

        public Director(DirectorRules rules, Difficulty difficulty)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _range = rules.RangeFor(difficulty);
            Factor = _range.Start;
            _factorByWave.Add(Factor);
        }

        /// <summary>Коефіцієнт складності k для хвилі, що готується або йде.</summary>
        public float Factor { get; private set; }

        /// <summary>Ворог, якого Рій додає проти головної вежі гравця; null — контрпіку немає.</summary>
        public EnemyKind? Counter { get; private set; }

        /// <summary>Підсумок попередньої хвилі; null, поки перша не закінчилася.</summary>
        public WaveReport LastReport { get; private set; }

        /// <summary>Вежа, на яку гравець поклався минулої хвилі: завдала більше шкоди, ніж поріг контрпіку.</summary>
        public TowerKind? DominantTower => LastReport == null ? null : DominantTowerOf(LastReport);

        /// <summary>Минула хвиля: жодної втрати й великий запас оборони.</summary>
        public bool IsPlayerDominating => LastReport != null && IsDominated(LastReport);

        /// <summary>Куди зрушило k після минулої хвилі: 1 — зросло, −1 — впало, 0 — не змінилося.</summary>
        public int FactorTrend =>
            _factorByWave.Count < 2 ? 0 : Factor.CompareTo(_factorByWave[_factorByWave.Count - 2]);

        /// <summary>Вимоги до хвилі, що готується.</summary>
        public WaveDemand Demand => new WaveDemand(Factor, Counter, _rules.Counter.BudgetPercent);

        /// <summary>k кожної хвилі, починаючи з першої.</summary>
        public IReadOnlyList<float> FactorByWave => _factorByWave;

        public FactorRange Range => _range;

        /// <summary>Надбавка до нагороди за ворогів цієї хвилі, %; 0 — звичайна нагорода.</summary>
        public int RewardBonusPercent { get; private set; }

        public SwarmMood Mood
        {
            get
            {
                var shift = Factor / _range.Start - 1f;
                var limit = _rules.MoodPercent / 100f + Epsilon;
                if (shift < -limit)
                    return SwarmMood.Calm;
                return shift > limit ? SwarmMood.Pressing : SwarmMood.Adapting;
            }
        }

        /// <summary>Хід Рою: оцінює закінчену хвилю й готує наступну.</summary>
        public void Consider(WaveReport report)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));
            if (report.Wave != _factorByWave.Count)
                throw new InvalidOperationException($"Директор чекає на підсумок хвилі {_factorByWave.Count}, а отримав {report.Wave}");

            RewardBonusPercent = 0;
            if (report.Wave > _rules.LearningWaves)
                React(report);
            Counter = report.Wave >= _rules.LearningWaves ? CounterTo(report) : null;
            LastReport = report;
            _factorByWave.Add(Factor);
        }

        private EnemyKind? CounterTo(WaveReport report) =>
            DominantTowerOf(report) is { } tower ? _rules.Counter.AnswerTo(tower) : null;

        private TowerKind? DominantTowerOf(WaveReport report) =>
            report.MainTowerShare * 100f > _rules.Counter.DamagePercent + Epsilon ? report.MainTower : null;

        private bool IsDominated(WaveReport report) =>
            report.LivesLost == 0 && report.Margin >= _rules.DominatingMargin;

        private void React(WaveReport report)
        {
            if (report.LivesLost >= _rules.StrugglingLives)
            {
                Factor = Math.Max(_range.Min, Factor * _rules.Lower);
            }
            else if (IsDominated(report))
            {
                RewardBonusPercent = _rules.RewardBonusPercent;
                var isMercy = report.LivesLeft * 100 < report.MaxLives * _rules.MercyPercent;
                if (!isMercy)
                    Factor = Math.Min(_range.Max, Factor * _rules.Raise);
            }
        }
    }
}
