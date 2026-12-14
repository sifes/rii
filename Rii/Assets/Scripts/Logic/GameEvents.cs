using System;
using Rii.Waves;
using UnityEngine;

namespace Rii
{
    /// <summary>Вежі гравця з GDD.</summary>
    public enum TowerKind
    {
        Laser,
        Impulse,
        Lag,
        Miner,
    }

    /// <summary>Шкода, яку вежа завдала ворогу.</summary>
    public readonly struct EnemyDamage
    {
        public EnemyDamage(Vector2Int cell, TowerKind source, float amount)
        {
            Cell = cell;
            Source = source;
            Amount = amount;
        }

        /// <summary>Клітинка, на якій ворог отримав шкоду.</summary>
        public Vector2Int Cell { get; }

        public TowerKind Source { get; }

        /// <summary>Справді завдана шкода, без надлишку понад залишок HP.</summary>
        public float Amount { get; }
    }

    /// <summary>Вежа спрацювала: вистрілила, сповільнила ворогів або дала золото.</summary>
    public readonly struct TowerAction
    {
        public TowerAction(TowerKind kind, Vector2 from, Vector2 to)
        {
            Kind = kind;
            From = from;
            To = to;
        }

        public TowerKind Kind { get; }
        public Vector2 From { get; }

        /// <summary>Ціль пострілу або центр вибуху; у Лага й Майнера — сама вежа.</summary>
        public Vector2 To { get; }
    }

    /// <summary>Загибель ворога на полі.</summary>
    public readonly struct EnemyDeath
    {
        public EnemyDeath(EnemyKind kind, Vector2 position)
        {
            Kind = kind;
            Position = position;
        }

        public EnemyKind Kind { get; }
        public Vector2 Position { get; }
    }

    /// <summary>
    /// Події, якими модулі гри повідомляють одне одного. Один екземпляр на сесію:
    /// статичних подій немає, бо домен при вході в Play mode не перезавантажується.
    /// </summary>
    public sealed class GameEvents
    {
        /// <summary>У GDD — OnTowerPlaced.</summary>
        public event Action<Vector2Int, TowerKind> TowerPlaced;

        public event Action<Vector2Int, TowerKind> TowerUpgraded;

        /// <summary>Вежу продано: клітинка вже вільна.</summary>
        public event Action<Vector2Int, TowerKind> TowerSold;

        /// <summary>У GDD — OnEnemyDamaged.</summary>
        public event Action<EnemyDamage> EnemyDamaged;

        /// <summary>
        /// Ворога вбито. Настає після <see cref="EnemyDamaged"/>
        /// від смертельного пострілу, рівно один раз на ворога.
        /// </summary>
        public event Action<EnemyDeath> EnemyKilled;

        /// <summary>Вежа спрацювала. На правила не впливає, потрібно звукові й ефектам.</summary>
        public event Action<TowerAction> TowerActed;

        public void RaiseTowerPlaced(Vector2Int cell, TowerKind kind) => TowerPlaced?.Invoke(cell, kind);
        public void RaiseTowerUpgraded(Vector2Int cell, TowerKind kind) => TowerUpgraded?.Invoke(cell, kind);
        public void RaiseTowerSold(Vector2Int cell, TowerKind kind) => TowerSold?.Invoke(cell, kind);
        public void RaiseEnemyDamaged(EnemyDamage damage) => EnemyDamaged?.Invoke(damage);
        public void RaiseEnemyKilled(EnemyDeath death) => EnemyKilled?.Invoke(death);
        public void RaiseTowerActed(TowerAction action) => TowerActed?.Invoke(action);
    }
}
