using System;
using System.Collections.Generic;
using System.Linq;
using Rii.Navigation;
using Rii.Waves;

namespace Rii.Adaptation
{
    /// <summary>
    /// Тексти панелі намірів. Рій обіцяє лише те, що справді зробить:
    /// кількість ворогів береться з плану хвилі, а не з правил контрпіку.
    /// </summary>
    public static class IntentText
    {
        /// <param name="purchases">План хвилі, про яку йдеться.</param>
        /// <param name="debuts">Кого гравець побачить на цій хвилі вперше.</param>
        public static SwarmIntent For(Director director, WavePurchases purchases, IReadOnlyCollection<EnemyKind> debuts,
            RouteTrend route)
        {
            if (director == null)
                throw new ArgumentNullException(nameof(director));
            if (purchases == null)
                throw new ArgumentNullException(nameof(purchases));
            if (debuts == null)
                throw new ArgumentNullException(nameof(debuts));

            var bonus = director.RewardBonusPercent;
            return new SwarmIntent
            {
                Mood = director.Mood,
                Reward = bonus > 0 ? $"+{bonus}% золота за ворогів" : string.Empty,
                Observation = Observation(director),
                Wave = string.Join("\n", WaveLines(director, purchases, debuts)),
                Route = RouteLine(route),
            };
        }

        /// <summary>Кого додано проти головної вежі, наприклад «+2 Щити»; null, якщо нікого.</summary>
        internal static string CounterLine(Director director, WavePurchases purchases) =>
            purchases.CounterCount > 0 && director.Counter is { } enemy
                ? $"+{purchases.CounterCount} {CountedOf(enemy, purchases.CounterCount)}"
                : null;

        private static string Observation(Director director)
        {
            var report = director.LastReport;
            if (report == null)
                return "Поки нічого, придивляється";
            // Нерозривний пробіл: довгий рядок переноситься перед «від», а не після.
            if (director.DominantTower is { } tower)
                return $"{Math.Round(report.MainTowerShare * 100f)}% шкоди — від\u00A0{GenitiveOf(tower)}";
            if (report.LivesLost > 0)
                return $"Ядро втратило {report.LivesLost} {UkrainianPlural.Choose(report.LivesLost, "життя", "життя", "життів")}";
            return director.IsPlayerDominating ? "Сильна оборона без втрат" : "Оборона тримається";
        }

        private static IEnumerable<string> WaveLines(Director director, WavePurchases purchases,
            IReadOnlyCollection<EnemyKind> debuts)
        {
            var hasBoss = purchases.CountOf(EnemyKind.Boss) > 0;
            var counter = purchases.CounterCount > 0 ? director.Counter : null;
            var onlyBits = purchases.Counts.Count == 1 && purchases.CountOf(EnemyKind.Bit) > 0;
            // Про боса й контрпік уже сказано окремо, а Біти знайомі з першої хвилі.
            var news = debuts.Where(kind => kind != EnemyKind.Boss && kind != EnemyKind.Bit && kind != counter)
                .Select(PluralOf).ToArray();

            if (hasBoss)
                yield return "Ядро-бос";
            if (counter != null)
                yield return CounterLine(director, purchases);
            if (news.Length > 0)
                yield return "Уперше: " + string.Join(", ", news);
            if (!hasBoss && counter == null && news.Length == 0)
                yield return onlyBits ? "Лише Біти" : "Звичайний склад";

            if (director.FactorTrend != 0)
                yield return director.FactorTrend > 0 ? "Рій сильнішає" : "Рій слабшає";
        }

        private static string RouteLine(RouteTrend route)
        {
            switch (route)
            {
                case RouteTrend.Shortest: return "Найкоротший шлях";
                case RouteTrend.North: return "Обхід через північ";
                case RouteTrend.South: return "Обхід через південь";
                case RouteTrend.Detour: return "Шукає обхід";
                default: throw new ArgumentOutOfRangeException(nameof(route), route, "Невідомий напрямок");
            }
        }

        private static string GenitiveOf(TowerKind tower)
        {
            switch (tower)
            {
                case TowerKind.Laser: return "Лазерів";
                case TowerKind.Impulse: return "Імпульсів";
                case TowerKind.Lag: return "Лагів";
                case TowerKind.Miner: return "Майнерів";
                default: throw new ArgumentOutOfRangeException(nameof(tower), tower, "Невідома вежа");
            }
        }

        private static string PluralOf(EnemyKind kind) => kind == EnemyKind.Swarm ? "Рійки" : CountedOf(kind, 2);

        // Рійків Рій купує групами, тож і рахує групами.
        private static string CountedOf(EnemyKind kind, int count)
        {
            switch (kind)
            {
                case EnemyKind.Bit: return UkrainianPlural.Choose(count, "Біт", "Біти", "Бітів");
                case EnemyKind.Jumper: return UkrainianPlural.Choose(count, "Стрибун", "Стрибуни", "Стрибунів");
                case EnemyKind.Shield: return UkrainianPlural.Choose(count, "Щит", "Щити", "Щитів");
                case EnemyKind.Swarm: return UkrainianPlural.Choose(count, "група", "групи", "груп") + " Рійків";
                case EnemyKind.Boss: return UkrainianPlural.Choose(count, "Ядро-бос", "Ядра-боси", "Ядер-босів");
                default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "Невідомий ворог");
            }
        }
    }
}
