using System;
using Rii.Game.Visual;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>Вимикач: кружок праворуч на бірюзовому — увімкнено.</summary>
    public sealed class UiToggle : MonoBehaviour
    {
        public const float Width = 60f;
        public const float Height = 32f;

        private const float KnobSize = 24f;
        private const float KnobMargin = (Height - KnobSize) / 2f;

        private Image _track;
        private Image _knob;

        public bool IsOn { get; private set; }

        public void Init(UiFactory ui, bool isOn, Action<bool> onChange)
        {
            _track = ui.Pill(transform, "Track", Palette.Player, Height, blocksClicks: true).Stretch();
            _knob = ui.Pill(transform, "Knob", Palette.Background, KnobSize);

            var button = _track.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };
            button.onClick.AddListener(() =>
            {
                Set(!IsOn);
                onChange(IsOn);
            });
            Set(isOn);
        }

        /// <summary>Показує стан, не повідомляючи про зміну.</summary>
        public void Set(bool isOn)
        {
            IsOn = isOn;
            _track.color = isOn ? Palette.Player : Palette.Line;
            _knob.color = isOn ? Palette.Background : Palette.Text;
            _knob.Place(new Vector2(isOn ? 1f : 0f, 0.5f), KnobMargin, 0f, KnobSize, KnobSize);
        }
    }
}
