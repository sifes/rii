using System;
using System.Collections.Generic;
using Rii.Economy;
using Rii.Game.Config;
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
        private const float TowerScale = 0.72f;
        private static readonly Vector2Int[] NoEnemies = Array.Empty<Vector2Int>();

        private GridMap _grid;
        private Wallet _wallet;
        private GameEvents _events;
        private ShapeFactory _shapes;
        private CellHighlighter _highlighter;
        private TowerConfig _selected;
        private Func<IReadOnlyCollection<Vector2Int>> _enemyCells = () => NoEnemies;

        public int TowerCount { get; private set; }

        public void Init(GridMap grid, Wallet wallet, GameEvents events, ShapeFactory shapes,
            CellHighlighter highlighter, TowerConfig selected)
        {
            _grid = grid;
            _wallet = wallet;
            _events = events;
            _shapes = shapes;
            _highlighter = highlighter;
            _selected = selected;
            _highlighter.CanAct = CanPlace;
        }

        /// <summary>Звідки брати клітинки, зайняті ворогами.</summary>
        public void SetEnemyCellsSource(Func<IReadOnlyCollection<Vector2Int>> source)
        {
            _enemyCells = source ?? (() => NoEnemies);
        }

        public PlacementResult Check(Vector2Int cell) => PlacementRules.Check(_grid, cell, _enemyCells());

        public bool CanPlace(Vector2Int cell) =>
            _wallet.CanAfford(_selected.Cost) && Check(cell) == PlacementResult.Ok;

        /// <returns>true, якщо вежу поставлено.</returns>
        public bool TryPlace(Vector2Int cell)
        {
            if (Check(cell) != PlacementResult.Ok || !_wallet.TrySpend(_selected.Cost))
                return false;

            _grid.SetBlocked(cell, true);
            var sprite = _selected.Sprite != null ? _selected.Sprite : _shapes.Square;
            SpriteObjects.Create(transform, $"{_selected.Kind} {cell.x},{cell.y}", sprite,
                Palette.Player, SortingOrders.Towers, CellMath.CellCenter(cell), TowerScale);
            TowerCount++;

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
