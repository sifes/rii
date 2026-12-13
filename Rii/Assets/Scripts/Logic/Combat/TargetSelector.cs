using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rii.Combat
{
    /// <summary>Те, у що може стріляти вежа.</summary>
    public interface ITargetable
    {
        /// <summary>Позиція в координатах клітинок.</summary>
        Vector2 Position { get; }

        /// <summary>Скільки клітинок лишилося пройти до Ядра.</summary>
        float RemainingPathLength { get; }

        bool IsAlive { get; }
    }

    /// <summary>Вибір цілі для вежі.</summary>
    public static class TargetSelector
    {
        /// <summary>
        /// Живий ворог у межах дальності (межа включна), якому лишилося найменше йти
        /// до Ядра. За рівності — перший у списку; null, якщо нікого немає.
        /// </summary>
        public static T ClosestToCore<T>(Vector2 from, float range, IEnumerable<T> candidates)
            where T : class, ITargetable
        {
            if (candidates == null)
                throw new ArgumentNullException(nameof(candidates));

            T best = null;
            foreach (var candidate in candidates)
            {
                if (!candidate.IsAlive || !IsWithin(candidate.Position, from, range))
                    continue;
                if (best == null || candidate.RemainingPathLength < best.RemainingPathLength)
                    best = candidate;
            }
            return best;
        }

        /// <summary>Записує в <paramref name="result"/> усіх живих у колі; межа входить.</summary>
        public static void InRadius<T>(Vector2 from, float radius, IEnumerable<T> candidates, List<T> result)
            where T : class, ITargetable
        {
            if (candidates == null)
                throw new ArgumentNullException(nameof(candidates));
            if (result == null)
                throw new ArgumentNullException(nameof(result));

            result.Clear();
            foreach (var candidate in candidates)
            {
                if (candidate.IsAlive && IsWithin(candidate.Position, from, radius))
                    result.Add(candidate);
            }
        }

        private static bool IsWithin(Vector2 point, Vector2 center, float radius) =>
            (point - center).sqrMagnitude <= radius * radius;
    }
}
