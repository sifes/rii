using System.Collections.Generic;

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

    /// <summary>Вихід одного ворога у хвилі.</summary>
    public readonly struct SpawnOrder
    {
        public SpawnOrder(EnemyKind kind, float delayAfter)
        {
            Kind = kind;
            DelayAfter = delayAfter;
        }

        public EnemyKind Kind { get; }

        /// <summary>Скільки секунд минає до виходу наступного ворога.</summary>
        public float DelayAfter { get; }
    }

    /// <summary>Вирішує, хто вийде у хвилі та в якому порядку.</summary>
    public interface IWavePlanner
    {
        IReadOnlyList<SpawnOrder> Plan(int wave);
    }
}
