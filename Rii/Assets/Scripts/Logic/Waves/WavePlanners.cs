using System;
using System.Collections.Generic;
using System.Linq;

namespace Rii.Waves
{
    /// <summary>Типи ворогів з GDD.</summary>
    public enum EnemyKind
    {
        Bit,
        Jumper,
        Shield,
        Swarm,
        Boss,
    }

    /// <summary>Вирішує, хто вийде у хвилі та в якому порядку.</summary>
    public interface IWavePlanner
    {
        IReadOnlyList<EnemyKind> Plan(int wave);
    }

    /// <summary>
    /// Тимчасовий планувальник прототипу: витрачає весь базовий бюджет на Бітів.
    /// На етапі 3 його замінить Директор.
    /// </summary>
    public sealed class BitsOnlyPlanner : IWavePlanner
    {
        private readonly WaveRules _rules;
        private readonly int _bitCost;

        public BitsOnlyPlanner(WaveRules rules, int bitCost)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (bitCost <= 0)
                throw new ArgumentOutOfRangeException(nameof(bitCost), bitCost, "Ціна Біта має бути більшою за нуль");
            _bitCost = bitCost;
        }

        public IReadOnlyList<EnemyKind> Plan(int wave) =>
            Enumerable.Repeat(EnemyKind.Bit, _rules.BaseBudgetFor(wave) / _bitCost).ToArray();
    }
}
