using System;
using Rii.Game.Config;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>
    /// Картка вежі в магазині. Вибрана світиться, а коли золота мало — сіріє з червоною ціною.
    /// Вибрати таку вежу однаково можна, щоб поставити її, щойно назбирається золото.
    /// </summary>
    public sealed class TowerCard : MonoBehaviour
    {
        private const float Padding = 12f;
        private const float IconLeft = 19f;
        private const float IconSize = 34f;
        private const float TextLeft = 72f;

        private UiShapes _shapes;
        private Image _glow;
        private Image _fill;
        private Image _frame;
        private Image _icon;
        private Image _coin;
        private TMP_Text _title;
        private TMP_Text _price;

        public TowerConfig Config { get; private set; }
        public bool IsSelected { get; private set; }
        public bool IsAffordable { get; private set; }

        public void Init(TowerConfig config, int key, UiFactory ui, ShapeFactory towerShapes, Action<TowerConfig> onClick)
        {
            Config = config;
            _shapes = ui.Shapes;

            const float spread = -UiShapes.GlowSpread;
            _glow = ui.Panel(transform, "Glow", Palette.Player, _shapes.Glow).Stretch(spread, spread, spread, spread);
            _fill = ui.Panel(transform, "Fill", Palette.Cell, _shapes.Panel, blocksClicks: true).Stretch();
            _frame = ui.Panel(transform, "Frame", Palette.Line, _shapes.Frame).Stretch();

            _icon = ui.Panel(transform, "Icon", Palette.Player, towerShapes.ForTower(config))
                .Place(new Vector2(0f, 0.5f), IconLeft, 0f, IconSize, IconSize);
            _title = ui.Label(transform, "Title", config.DisplayName, 18f, Palette.Text, true)
                .PlaceRow(16f, 24f, TextLeft, Padding);
            ui.Label(transform, "Role", config.Role, 13.5f, Palette.TextMuted).PlaceRow(39f, 20f, TextLeft, Padding);
            _coin = ui.Panel(transform, "Coin", Palette.Gold, _shapes.Coin)
                .Place(new Vector2(0f, 1f), TextLeft, 63f, 14f, 14f);
            _price = ui.Label(transform, "Price", config.Cost.ToString(), 17f, Palette.Gold, true)
                .PlaceRow(59f, 22f, TextLeft + 20f, Padding);

            var keyBox = ui.Panel(transform, "Key", Palette.TextMuted, _shapes.Frame)
                .Place(Vector2.one, Padding, 16f, 22f, 22f);
            keyBox.pixelsPerUnitMultiplier = 2f;
            ui.Label(keyBox.transform, "Number", key.ToString(), 13f, Palette.TextMuted, true, TextAlignmentOptions.Center)
                .Stretch();

            ui.MakeClickable(_fill, () => onClick(config));
            SetState(isSelected: false, isAffordable: true);
        }

        public void SetState(bool isSelected, bool isAffordable)
        {
            IsSelected = isSelected;
            IsAffordable = isAffordable;

            _glow.enabled = isSelected;
            _fill.color = isSelected ? Palette.ActiveFill : Palette.Cell;
            _frame.sprite = isSelected ? _shapes.BoldFrame : _shapes.Frame;
            _frame.color = isSelected ? Palette.Player : Palette.Line;

            _icon.color = isAffordable ? Palette.Player : Palette.IconMuted;
            _title.color = isAffordable ? Palette.Text : Palette.TextMuted;
            _price.color = _coin.color = isAffordable ? Palette.Gold : Palette.Unaffordable;
        }
    }
}
