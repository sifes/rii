using System;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>Повзунок гучності з відсотками праворуч; крок — один відсоток.</summary>
    public sealed class VolumeSlider : MonoBehaviour
    {
        public const float Width = 352f;
        public const float Height = 32f;

        private const float TrackWidth = 280f;
        private const float TrackHeight = 6f;
        private const float KnobSize = 22f;

        private Slider _slider;
        private TMP_Text _percent;

        /// <summary>Гучність від 0 до 1.</summary>
        public float Value => _slider.value / 100f;
        public string Text => _percent.text;

        /// <summary>Смуга, по якій можна клацнути або тягнути.</summary>
        public RectTransform Track { get; private set; }

        public void Init(UiFactory ui, float volume, Action<float> onChange)
        {
            // Прозора зона кліку вища за смугу, щоб у неї було легко влучити.
            var area = ui.Panel(transform, "Track", Color.clear, blocksClicks: true)
                .Place(new Vector2(0f, 0.5f), 0f, 0f, TrackWidth, Height);
            Track = area.rectTransform;
            ui.Pill(Track, "Back", Palette.Line, TrackHeight).Stretch(0f, Inset(TrackHeight), 0f, Inset(TrackHeight));
            var fill = ui.Pill(Track, "Fill", Palette.Player, TrackHeight);
            var knob = ui.Pill(Track, "Knob", Palette.Text, KnobSize);

            _percent = ui.Label(transform, "Percent", string.Empty, 18f, Palette.TextMuted, align: TextAlignmentOptions.Right)
                .Stretch(TrackWidth);

            _slider = area.gameObject.AddComponent<Slider>();
            _slider.transition = Selectable.Transition.None;
            _slider.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };
            _slider.fillRect = fill.Stretch(0f, Inset(TrackHeight), 0f, Inset(TrackHeight)).rectTransform;
            _slider.handleRect = knob.Stretch(-KnobSize / 2f, Inset(KnobSize), -KnobSize / 2f, Inset(KnobSize)).rectTransform;
            _slider.minValue = 0f;
            _slider.maxValue = 100f;
            _slider.wholeNumbers = true;
            _slider.value = volume * 100f;
            ShowPercent(_slider.value);

            _slider.onValueChanged.AddListener(value =>
            {
                ShowPercent(value);
                onChange(value / 100f);
            });
        }

        private void ShowPercent(float value) => _percent.text = $"{value:0}%";

        private static float Inset(float height) => (Height - height) / 2f;
    }
}
