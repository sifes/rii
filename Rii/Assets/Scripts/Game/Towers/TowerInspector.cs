using System;
using Rii.Economy;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Поставлена вежа, яку гравець відкрив, та дії з нею: покращити або продати.
    /// Одночасно можна або будувати, або оглядати: вибір у магазині закриває огляд і навпаки.
    /// </summary>
    public sealed class TowerInspector
    {
        private readonly TowerBuilder _builder;
        private readonly Wallet _wallet;
        private readonly GameEvents _events;

        public TowerInspector(TowerBuilder builder, Wallet wallet, GameEvents events)
        {
            _builder = builder;
            _wallet = wallet;
            _events = events;
            _builder.SelectionChanged += OnShopSelectionChanged;
        }

        /// <summary>Відкрито іншу вежу, вежу покращено або огляд закрито.</summary>
        public event Action Changed;

        /// <summary>Відкрита вежа або null.</summary>
        public Tower Current { get; private set; }

        public bool CanUpgrade => Current != null && !_builder.IsLocked && !Current.Level.IsMax &&
                                  _wallet.CanAfford(Current.Level.UpgradeCost);

        /// <returns>false, якщо на клітинці немає вежі; відкритий огляд тоді не змінюється.</returns>
        public bool Inspect(Vector2Int cell)
        {
            if (_builder.IsLocked || !_builder.TryGetTower(cell, out var tower))
                return false;

            _builder.Deselect();
            SetCurrent(tower);
            return true;
        }

        public void Close() => SetCurrent(null);

        /// <returns>true, якщо вежу покращено.</returns>
        public bool TryUpgrade()
        {
            if (!CanUpgrade || !_wallet.TrySpend(Current.Level.UpgradeCost))
                return false;

            Current.Upgrade();
            _events.RaiseTowerUpgraded(Current.Cell, Current.Config.Kind);
            Changed?.Invoke();
            return true;
        }

        /// <returns>true, якщо вежу продано.</returns>
        public bool TrySell()
        {
            if (Current == null || _builder.IsLocked)
                return false;

            var sold = Current;
            SetCurrent(null);
            _builder.Remove(sold);
            _wallet.Refund(sold.Level.Refund);
            _events.RaiseTowerSold(sold.Cell, sold.Config.Kind);
            return true;
        }

        private void SetCurrent(Tower tower)
        {
            if (Current == tower)
                return;

            Current = tower;
            Changed?.Invoke();
        }

        private void OnShopSelectionChanged()
        {
            if (_builder.Selected != null)
                Close();
        }
    }
}
