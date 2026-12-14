using System;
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
        /// Ворога вбито; аргумент — клітинка загибелі. Настає після <see cref="EnemyDamaged"/>
        /// від смертельного пострілу, рівно один раз на ворога.
        /// </summary>
        public event Action<Vector2Int> EnemyKilled;

        public void RaiseTowerPlaced(Vector2Int cell, TowerKind kind) => TowerPlaced?.Invoke(cell, kind);
        public void RaiseTowerUpgraded(Vector2Int cell, TowerKind kind) => TowerUpgraded?.Invoke(cell, kind);
        public void RaiseTowerSold(Vector2Int cell, TowerKind kind) => TowerSold?.Invoke(cell, kind);
        public void RaiseEnemyDamaged(EnemyDamage damage) => EnemyDamaged?.Invoke(damage);
        public void RaiseEnemyKilled(Vector2Int cell) => EnemyKilled?.Invoke(cell);
    }
}
