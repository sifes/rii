using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    public enum ButtonStyle
    {
        Normal,

        /// <summary>Головна дія екрана.</summary>
        Primary,

        /// <summary>Увімкнений перемикач.</summary>
        Active,

        /// <summary>Зараз недоступна, клік нічого не робить.</summary>
        Disabled,
    }

    /// <summary>Кнопка, вигляд якої змінюється разом зі станом.</summary>
    public sealed class UiButton : MonoBehaviour
    {
        private Button _button;
        private Image _fill;
        private Image _frame;
        private TMP_Text _label;
        private UiShapes _shapes;

        public ButtonStyle Style { get; private set; }

        public string Text
        {
            get => _label.text;
            set => _label.text = value;
        }

        public void Init(Button button, Image fill, Image frame, TMP_Text label, UiShapes shapes)
        {
            _button = button;
            _fill = fill;
            _frame = frame;
            _label = label;
            _shapes = shapes;
        }

        public void SetStyle(ButtonStyle style)
        {
            Style = style;
            _button.interactable = style != ButtonStyle.Disabled;
            _button.colors = UiFactory.LightOn(isBright: style == ButtonStyle.Primary);

            var isActive = style == ButtonStyle.Active;
            _fill.color = style == ButtonStyle.Primary ? Palette.Player : isActive ? Palette.ActiveFill : Palette.Cell;
            _frame.enabled = style != ButtonStyle.Primary;
            _frame.sprite = isActive ? _shapes.BoldFrame : _shapes.Frame;
            _frame.color = isActive ? Palette.Player : Palette.Line;
            _label.color = LabelColor(style);
        }

        private static Color LabelColor(ButtonStyle style)
        {
            switch (style)
            {
                case ButtonStyle.Primary: return Palette.Background;
                case ButtonStyle.Active: return Palette.Player;
                case ButtonStyle.Disabled: return Palette.TextMuted;
                default: return Palette.Text;
            }
        }
    }
}
