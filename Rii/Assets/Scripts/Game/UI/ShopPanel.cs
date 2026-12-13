using System.Collections.Generic;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Towers;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Магазин веж: картки в порядку клавіш 1–4, клік вибирає вежу.</summary>
    public sealed class ShopPanel : MonoBehaviour
    {
        private const float CardSpacing = 12f;

        private readonly List<TowerCard> _cards = new List<TowerCard>();

        private Wallet _wallet;
        private TowerBuilder _builder;

        public IReadOnlyList<TowerCard> Cards => _cards;

        public void Init(IReadOnlyList<TowerConfig> shop, Wallet wallet, TowerBuilder builder, UiFactory ui,
            ShapeFactory towerShapes)
        {
            _wallet = wallet;
            _builder = builder;

            for (var i = 0; i < shop.Count; i++)
            {
                var slot = ui.Group(transform, $"Card {shop[i].Kind}");
                PlaceInRow(slot, i, shop.Count);
                var card = slot.gameObject.AddComponent<TowerCard>();
                card.Init(shop[i], i + 1, ui, towerShapes, builder.Select);
                _cards.Add(card);
            }

            _wallet.Changed += OnGoldChanged;
            _builder.SelectionChanged += Refresh;
            Refresh();
        }

        // Картки ділять ширину магазину порівну, між ними — однаковий проміжок.
        private static void PlaceInRow(RectTransform slot, int index, int count)
        {
            slot.anchorMin = new Vector2(index / (float)count, 0f);
            slot.anchorMax = new Vector2((index + 1) / (float)count, 1f);
            slot.offsetMin = new Vector2(CardSpacing * index / count, 0f);
            slot.offsetMax = new Vector2(-CardSpacing * (count - 1 - index) / count, 0f);
        }

        private void OnDestroy()
        {
            if (_wallet == null)
                return;

            _wallet.Changed -= OnGoldChanged;
            _builder.SelectionChanged -= Refresh;
        }

        private void OnGoldChanged(int gold) => Refresh();

        private void Refresh()
        {
            foreach (var card in _cards)
                card.SetState(_builder.Selected == card.Config, _wallet.CanAfford(card.Config.Cost));
        }
    }
}
