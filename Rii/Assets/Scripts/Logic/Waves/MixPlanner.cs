using System;
using System.Collections.Generic;
using System.Linq;

namespace Rii.Waves
{
    /// <summary>Скільки коштує покупка ворога в бюджеті хвилі та кого вона дає.</summary>
    public readonly struct EnemyPrice
    {
        public EnemyPrice(int cost, int groupSize = 1, float groupInterval = 0f)
        {
            if (cost <= 0)
                throw new ArgumentOutOfRangeException(nameof(cost), cost, "Ціна має бути більшою за нуль");
            if (groupSize < 1)
                throw new ArgumentOutOfRangeException(nameof(groupSize), groupSize, "У групі має бути хоча б один ворог");
            if (float.IsNaN(groupInterval) || groupInterval < 0f)
                throw new ArgumentOutOfRangeException(nameof(groupInterval), groupInterval, "Інтервал не може бути від'ємним");

            Cost = cost;
            GroupSize = groupSize;
            GroupInterval = groupInterval;
        }

        /// <summary>Ціна однієї покупки: ворога або цілої групи.</summary>
        public int Cost { get; }

        public int GroupSize { get; }

        /// <summary>Секунди між ворогами однієї групи.</summary>
        public float GroupInterval { get; }
    }

    /// <summary>Частка бюджету, яку хвиля витрачає на один тип ворога.</summary>
    public readonly struct MixShare
    {
        public MixShare(EnemyKind kind, int fromWave, int sharePercent)
        {
            if (sharePercent < 0 || sharePercent > 100)
                throw new ArgumentOutOfRangeException(nameof(sharePercent), sharePercent, "Частка має бути від 0 до 100");

            Kind = kind;
            FromWave = fromWave;
            SharePercent = sharePercent;
        }

        public EnemyKind Kind { get; }

        /// <summary>Хвиля, з якої ворог починає виходити.</summary>
        public int FromWave { get; }

        public int SharePercent { get; }
    }

    /// <summary>
    /// Склад хвилі за сталими частками: спершу бос, потім частки типів, решта бюджету — на Бітів.
    /// Типи перемішано рівномірно, бос виходить останнім. Однакові вхідні дані дають однакову хвилю.
    /// На етапі 3 склад визначатиме Директор.
    /// </summary>
    public sealed class MixPlanner : IWavePlanner
    {
        // Похибка множення на дробове k не має забирати одиницю бюджету.
        private const double Epsilon = 1e-3;

        private readonly WaveRules _rules;
        private readonly float _budgetFactor;
        private readonly IReadOnlyDictionary<EnemyKind, EnemyPrice> _prices;
        private readonly IReadOnlyList<MixShare> _shares;
        private readonly int _bossWave;

        /// <param name="budgetFactor">Множник бюджету k; дробовий бюджет округлюється вниз.</param>
        /// <param name="bossWave">Хвиля, на якій виходить бос; 0 — боса немає.</param>
        public MixPlanner(WaveRules rules, float budgetFactor, IReadOnlyDictionary<EnemyKind, EnemyPrice> prices,
            IReadOnlyList<MixShare> shares, int bossWave)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _prices = prices ?? throw new ArgumentNullException(nameof(prices));
            _shares = shares ?? throw new ArgumentNullException(nameof(shares));
            if (!(budgetFactor > 0f))
                throw new ArgumentOutOfRangeException(nameof(budgetFactor), budgetFactor, "Множник має бути більшим за нуль");
            if (shares.Sum(share => share.SharePercent) > 100)
                throw new ArgumentException("Частки ворогів разом перевищують 100%", nameof(shares));

            _budgetFactor = budgetFactor;
            _bossWave = bossWave;
        }

        public int BudgetFor(int wave) => (int)Math.Floor(_rules.BaseBudgetFor(wave) * (double)_budgetFactor + Epsilon);

        /// <summary>Скільки покупок кожного типу робить хвиля.</summary>
        public IReadOnlyDictionary<EnemyKind, int> Purchases(int wave)
        {
            var purchases = new Dictionary<EnemyKind, int>();
            var budget = BudgetFor(wave);

            if (wave == _bossWave && budget >= PriceOf(EnemyKind.Boss).Cost)
            {
                purchases[EnemyKind.Boss] = 1;
                budget -= PriceOf(EnemyKind.Boss).Cost;
            }

            var left = budget;
            foreach (var share in _shares)
            {
                if (wave < share.FromWave)
                    continue;
                var cost = PriceOf(share.Kind).Cost;
                var count = budget * share.SharePercent / 100 / cost;
                if (count == 0)
                    continue;
                purchases[share.Kind] = count;
                left -= count * cost;
            }

            var bits = left / PriceOf(EnemyKind.Bit).Cost;
            if (bits > 0)
                purchases[EnemyKind.Bit] = bits;
            return purchases;
        }

        public IReadOnlyList<SpawnOrder> Plan(int wave)
        {
            // Покупка j із c однакових стає на місце (j + 0,5) / c, тому кожен тип розтягнуто на всю хвилю.
            var purchases = Purchases(wave);
            var queue = purchases
                .Where(purchase => purchase.Key != EnemyKind.Boss)
                .SelectMany(purchase => Enumerable.Range(0, purchase.Value)
                    .Select(j => (Kind: purchase.Key, Place: (j + 0.5) / purchase.Value)))
                .OrderBy(item => item.Place)
                .ThenBy(item => item.Kind)
                .Select(item => item.Kind)
                .ToList();
            if (purchases.ContainsKey(EnemyKind.Boss))
                queue.Add(EnemyKind.Boss);

            var orders = new List<SpawnOrder>();
            foreach (var kind in queue)
            {
                var price = PriceOf(kind);
                for (var i = 1; i < price.GroupSize; i++)
                    orders.Add(new SpawnOrder(kind, price.GroupInterval));
                orders.Add(new SpawnOrder(kind, _rules.SpawnInterval));
            }
            return orders;
        }

        private EnemyPrice PriceOf(EnemyKind kind)
        {
            if (_prices.TryGetValue(kind, out var price))
                return price;
            throw new InvalidOperationException($"Хвилі потрібен ворог {kind}, але його ціни не задано");
        }
    }
}
