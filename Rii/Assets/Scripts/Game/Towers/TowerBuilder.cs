using System;
using System.Collections.Generic;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Enemies;
using Rii.Game.Grid;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Ставить вибрану вежу на клітинку: перевіряє правила й золото, списує ціну,
    /// займає клітинку й повідомляє <see cref="GameEvents.TowerPlaced"/>.
    /// Вибір лишається після розміщення, тож можна ставити кілька веж поспіль.
    /// </summary>
    public sealed class TowerBuilder : MonoBehaviour
    {
        private readonly Dictionary<Vector2Int, Tower> _towers = new Dictionary<Vector2Int, Tower>();

        private GridMap _grid;
        private Wallet _wallet;
        private GameEvents _events;
        private EnemyRegistry _enemies;
        private ShapeFactory _shapes;
        private CellHighlighter _highlighter;

        /// <summary>Вибір вежі змінився або його знято.</summary>
        public event Action SelectionChanged;

        public IReadOnlyCollection<Tower> Towers => _towers.Values;

        /// <summary>Вежа, яку буде поставлено; null — нічого не вибрано.</summary>
        public TowerConfig Selected { get; private set; }

        /// <summary>Рівень закінчено: вежі більше не ставляться.</summary>
        public bool IsLocked { get; set; }

        public void Init(GridMap grid, Wallet wallet, GameEvents events, EnemyRegistry enemies,
            ShapeFactory shapes, CellHighlighter highlighter)
        {
            _grid = grid;
            _wallet = wallet;
            _events = events;
            _enemies = enemies;
            _shapes = shapes;
            _highlighter = highlighter;
        }

        public void Select(TowerConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));
            SetSelected(config);
        }

        public void Deselect() => SetSelected(null);

        public bool TryGetTower(Vector2Int cell, out Tower tower) => _towers.TryGetValue(cell, out tower);

        public PlacementResult Check(Vector2Int cell) => PlacementRules.Check(_grid, cell, _enemies.OccupiedCells());

        public bool CanPlace(Vector2Int cell) =>
            !IsLocked && Selected != null && _wallet.CanAfford(Selected.Cost) && Check(cell) == PlacementResult.Ok;

        /// <returns>true, якщо вежу поставлено.</returns>
        public bool TryPlace(Vector2Int cell)
        {
            if (!CanPlace(cell) || !_wallet.TrySpend(Selected.Cost))
                return false;

            _grid.SetBlocked(cell, true);

            var go = new GameObject($"{Selected.Kind} {cell.x},{cell.y}");
            go.transform.SetParent(transform, false);
            var tower = AddTower(go, Selected.Kind);
            tower.Init(Selected, cell, _enemies, _wallet, _events, _shapes);
            _towers.Add(cell, tower);

            _events.RaiseTowerPlaced(cell, Selected.Kind);
            return true;
        }

        /// <summary>Прибирає вежу з поля й звільняє клітинку. Золото повертає той, хто викликав.</summary>
        public void Remove(Tower tower)
        {
            if (!_towers.Remove(tower.Cell))
                throw new InvalidOperationException($"На клітинці {tower.Cell} немає цієї вежі");

            _grid.SetBlocked(tower.Cell, false);
            // Знищення настане в кінці кадру, а стріляти вежа має перестати вже зараз.
            tower.gameObject.SetActive(false);
            Destroy(tower.gameObject);
        }

        private static Tower AddTower(GameObject go, TowerKind kind)
        {
            switch (kind)
            {
                case TowerKind.Laser: return go.AddComponent<LaserTower>();
                case TowerKind.Impulse: return go.AddComponent<ImpulseTower>();
                case TowerKind.Lag: return go.AddComponent<LagTower>();
                case TowerKind.Miner: return go.AddComponent<MinerTower>();
                default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "Невідома вежа");
            }
        }

        private void SetSelected(TowerConfig config)
        {
            if (Selected == config)
                return;

            Selected = config;
            // Поки вежу не вибрано, рамка під курсором нейтральна.
            if (config == null)
                _highlighter.CanAct = null;
            else
                _highlighter.CanAct = CanPlace;
            SelectionChanged?.Invoke();
        }
    }
}
