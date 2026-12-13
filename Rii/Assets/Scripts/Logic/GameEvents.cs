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

    /// <summary>
    /// Події, якими модулі гри повідомляють одне одного. Один екземпляр на сесію:
    /// статичних подій немає, бо домен при вході в Play mode не перезавантажується.
    /// </summary>
    public sealed class GameEvents
    {
        /// <summary>У GDD — OnTowerPlaced.</summary>
        public event Action<Vector2Int, TowerKind> TowerPlaced;

        public void RaiseTowerPlaced(Vector2Int cell, TowerKind kind) => TowerPlaced?.Invoke(cell, kind);
    }
}
