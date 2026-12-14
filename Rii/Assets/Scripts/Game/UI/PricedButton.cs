using System;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>Кнопка дії з вежею: назва ліворуч, сума золота й клавіша праворуч.</summary>
    public sealed class PricedButton : MonoBehaviour
    {
        private const float SidePadding = 10f;
        private const float KeySize = 22f;

        private UiButton _button;
        private TMP_Text _caption;
        private TMP_Text _price;
        private TMP_Text _key;
        private Image _keyFrame;

        public string Price => _price.text;
        public ButtonStyle Style => _button.Style;

        public void Init(UiFactory ui, string caption, string key, Action onClick)
        {
            _button = ui.Button(transform, "Button", string.Empty, 16f, onClick).Stretch();
            var face = _button.transform;
            _caption = ui.Label(face, "Caption", caption, 16f, Palette.Text, true).Stretch(SidePadding);
            _price = ui.Label(face, "Price", string.Empty, 16f, Palette.Gold, true, TextAlignmentOptions.Right)
                .Stretch(right: SidePadding + KeySize + 8f);
            _keyFrame = ui.Panel(face, "Key", Palette.Line, ui.Shapes.Frame)
                .Place(new Vector2(1f, 0.5f), SidePadding, 0f, KeySize, KeySize);
            _keyFrame.pixelsPerUnitMultiplier = 2f;
            _key = ui.Label(_keyFrame.transform, "Letter", key, 13f, Palette.Text, true, TextAlignmentOptions.Center).Stretch();
        }

        /// <summary>Недоступна кнопка показує ціну червоним: золота не вистачає.</summary>
        public void Show(string price, ButtonStyle style)
        {
            _price.text = price;
            _button.SetStyle(style);

            var isPrimary = style == ButtonStyle.Primary;
            var isDisabled = style == ButtonStyle.Disabled;
            var color = isPrimary ? Palette.Background : isDisabled ? Palette.TextMuted : Palette.Text;
            _caption.color = _key.color = color;
            _keyFrame.color = isPrimary ? Palette.Background : Palette.Line;
            _price.color = isPrimary ? Palette.Background : isDisabled ? Palette.Unaffordable : Palette.Gold;
        }
    }
}
