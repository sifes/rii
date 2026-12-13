using System;
using System.Collections.Generic;
using Rii.Waves;

namespace Rii.Adaptation
{
    /// <summary>Стартове k і межі, за які воно не виходить.</summary>
    public readonly struct FactorRange
    {
        public FactorRange(float start, float min, float max)
        {
            if (!(min > 0f) || !(min <= start) || !(start <= max))
                throw new ArgumentException($"Має бути 0 < мінімум ≤ старт ≤ максимум, отримано {min}, {start}, {max}");

            Start = start;
            Min = min;
            Max = max;
        }

        public float Start { get; }
        public float Min { get; }
        public float Max { get; }
    }

    /// <summary>Контрпік: коли Рій відповідає на одну вежу й чим саме. Значення за замовчуванням — з GDD.</summary>
    public sealed class CounterRules
    {
        private static readonly Dictionary<TowerKind, EnemyKind> GddAnswers = new Dictionary<TowerKind, EnemyKind>
        {
            [TowerKind.Laser] = EnemyKind.Shield,
            [TowerKind.Impulse] = EnemyKind.Jumper,
        };

        private readonly IReadOnlyDictionary<TowerKind, EnemyKind> _answers;

        /// <param name="answers">Хто стійкий до вежі; null — пари з GDD.</param>
        public CounterRules(IReadOnlyDictionary<TowerKind, EnemyKind> answers = null, int damagePercent = 60, int budgetPercent = 30)
        {
            if (damagePercent < 0 || damagePercent > 100)
                throw new ArgumentOutOfRangeException(nameof(damagePercent), damagePercent, "Відсоток має бути від 0 до 100");
            if (budgetPercent < 0 || budgetPercent > 100)
                throw new ArgumentOutOfRangeException(nameof(budgetPercent), budgetPercent, "Відсоток має бути від 0 до 100");

            _answers = answers ?? GddAnswers;
            DamagePercent = damagePercent;
            BudgetPercent = budgetPercent;
        }

        /// <summary>Вежа має завдати більше за цей відсоток шкоди хвилі.</summary>
        public int DamagePercent { get; }

        /// <summary>Яку частину бюджету Рій витрачає на стійких ворогів, %.</summary>
        public int BudgetPercent { get; }

        /// <summary>Ворог проти цієї вежі або null, якщо відповіді на неї немає.</summary>
        public EnemyKind? AnswerTo(TowerKind tower) => _answers.TryGetValue(tower, out var enemy) ? enemy : (EnemyKind?)null;
    }

    /// <summary>Числа Директора (GDD: «Директор: адаптивна складність»). Значення за замовчуванням — з GDD.</summary>
    public sealed class DirectorRules
    {
        private readonly FactorRange _easy;
        private readonly FactorRange _normal;
        private readonly FactorRange _hard;

        public DirectorRules()
            : this(new FactorRange(0.85f, 0.7f, 1f), new FactorRange(1f, 0.85f, 1.2f), new FactorRange(1.15f, 1f, 1.4f))
        {
        }

        public DirectorRules(FactorRange easy, FactorRange normal, FactorRange hard,
            int learningWaves = 3, float dominatingMargin = 1.5f, float raise = 1.1f, int rewardBonusPercent = 10,
            int strugglingLives = 3, float lower = 0.9f, int mercyPercent = 25, int moodPercent = 5,
            CounterRules counter = null)
        {
            if (learningWaves < 0)
                throw new ArgumentOutOfRangeException(nameof(learningWaves), learningWaves, "Кількість хвиль не може бути від'ємною");
            if (!(dominatingMargin > 0f))
                throw new ArgumentOutOfRangeException(nameof(dominatingMargin), dominatingMargin, "Запас оборони має бути більшим за нуль");
            if (!(raise >= 1f))
                throw new ArgumentOutOfRangeException(nameof(raise), raise, "Множник зростання не може бути меншим за 1");
            if (rewardBonusPercent < 0)
                throw new ArgumentOutOfRangeException(nameof(rewardBonusPercent), rewardBonusPercent, "Надбавка не може бути від'ємною");
            if (strugglingLives < 1)
                throw new ArgumentOutOfRangeException(nameof(strugglingLives), strugglingLives, "Потрібна хоча б одна втрата");
            if (!(lower > 0f) || lower > 1f)
                throw new ArgumentOutOfRangeException(nameof(lower), lower, "Множник спаду має бути від 0 до 1");
            if (mercyPercent < 0 || mercyPercent > 100)
                throw new ArgumentOutOfRangeException(nameof(mercyPercent), mercyPercent, "Відсоток має бути від 0 до 100");
            if (moodPercent < 0 || moodPercent > 100)
                throw new ArgumentOutOfRangeException(nameof(moodPercent), moodPercent, "Відсоток має бути від 0 до 100");

            _easy = easy;
            _normal = normal;
            _hard = hard;
            LearningWaves = learningWaves;
            DominatingMargin = dominatingMargin;
            Raise = raise;
            RewardBonusPercent = rewardBonusPercent;
            StrugglingLives = strugglingLives;
            Lower = lower;
            MercyPercent = mercyPercent;
            MoodPercent = moodPercent;
            Counter = counter ?? new CounterRules();
        }

        /// <summary>
        /// Скільки перших хвиль Директор лише збирає дані: k після них не змінюється,
        /// а перша відповідь на вежі настає одразу після останньої з них.
        /// </summary>
        public int LearningWaves { get; }

        /// <summary>Запас оборони M, з якого гравець домінує.</summary>
        public float DominatingMargin { get; }

        /// <summary>У скільки разів росте k, коли гравець домінує.</summary>
        public float Raise { get; }

        /// <summary>Надбавка до нагороди за ворогів наступної хвилі, коли гравець домінує, %.</summary>
        public int RewardBonusPercent { get; }

        /// <summary>Скільки життів треба втратити за хвилю, щоб Рій послабив натиск.</summary>
        public int StrugglingLives { get; }

        /// <summary>У скільки разів змінюється k, коли гравцю важко.</summary>
        public float Lower { get; }

        /// <summary>Правило милосердя: коли життів менше за цей відсоток, k не зростає.</summary>
        public int MercyPercent { get; }

        /// <summary>На скільки відсотків k має відійти від стартового, щоб змінився стан Рою.</summary>
        public int MoodPercent { get; }

        public CounterRules Counter { get; }

        public FactorRange RangeFor(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Easy: return _easy;
                case Difficulty.Normal: return _normal;
                case Difficulty.Hard: return _hard;
                default: throw new ArgumentOutOfRangeException(nameof(difficulty), difficulty, "Невідома складність");
            }
        }
    }
}
