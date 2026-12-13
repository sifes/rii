using System.Collections.Generic;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Enemies;
using Rii.Game.Grid;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Ставить вежу на клітинку під курсором за ЛКМ: перевіряє правила й золото,
    /// списує ціну, займає клітинку й повідомляє <see cref="GameEvents.TowerPlaced"/>.
    /// На етапі 1 вибрано завжди Лазер.
    /// </summary>
    public sealed class TowerBuilder : MonoBehaviour
    {
        private readonly Dictionary<Vector2Int, LaserTower> _towers = new Dictionary<Vector2Int, LaserTower>();

        private GridMap _grid;
        private Wallet _wallet;
        private GameEvents _events;
        private EnemyRegistry _enemies;
        private ShapeFactory _shapes;
        private CellHighlighter _highlighter;
        private TowerConfig _selected;

        public IReadOnlyCollection<LaserTower> Towers => _towers.Values;

        /// <summary>Рівень закінчено: вежі більше не ставляться.</summary>
        public bool IsLocked { get; set; }

        public void Init(GridMap grid, Wallet wallet, GameEvents events, EnemyRegistry enemies,
            ShapeFactory shapes, CellHighlighter highlighter, TowerConfig selected)
        {
            _grid = grid;
            _wallet = wallet;
            _events = events;
            _enemies = enemies;
            _shapes = shapes;
            _highlighter = highlighter;
            _selected = selected;
            _highlighter.CanAct = CanPlace;
        }

        public bool TryGetTower(Vector2Int cell, out LaserTower tower) => _towers.TryGetValue(cell, out tower);

        public PlacementResult Check(Vector2Int cell) => PlacementRules.Check(_grid, cell, _enemies.OccupiedCells());

        public bool CanPlace(Vector2Int cell) =>
            !IsLocked && _wallet.CanAfford(_selected.Cost) && Check(cell) == PlacementResult.Ok;

        /// <returns>true, якщо вежу поставлено.</returns>
        public bool TryPlace(Vector2Int cell)
        {
            if (IsLocked || Check(cell) != PlacementResult.Ok || !_wallet.TrySpend(_selected.Cost))
                return false;

            _grid.SetBlocked(cell, true);

            var go = new GameObject($"{_selected.Kind} {cell.x},{cell.y}");
            go.transform.SetParent(transform, false);
            var tower = go.AddComponent<LaserTower>();
            tower.Init(_selected, cell, _enemies, _shapes);
            _towers.Add(cell, tower);

            _events.RaiseTowerPlaced(cell, _selected.Kind);
            return true;
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
                return;

            if (_highlighter.HoveredCell is { } cell)
                TryPlace(cell);
        }
    }
}
