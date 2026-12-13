using System;
using Rii.Game.Visual;
using Rii.Session;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>
    /// Налаштування: гучність і повний екран. Спільна для меню й паузи.
    /// Звук під'єднають на етапі 4, поки що гучність лише зберігається.
    /// </summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
        public const float Width = 640f;
        public const float Height = 340f;

        private const float RowsTop = 80f;
        private const float RowHeight = 76f;
        private const float RowStep = 92f;
        private const float RowPadding = 24f;

        private static readonly Vector2 RightMiddle = new Vector2(1f, 0.5f);

        public UiButton BackButton { get; private set; }
        public VolumeSlider Music { get; private set; }
        public VolumeSlider Effects { get; private set; }
        public UiToggle FullScreen { get; private set; }

        public void Init(UiFactory ui, GameSettings settings, Action onBack)
        {
            BackButton = ui.Header(transform, "Налаштування", onBack);
            Music = AddSlider(ui, 0, "Музика", settings.MusicVolume, volume => settings.MusicVolume = volume);
            Effects = AddSlider(ui, 1, "Ефекти", settings.EffectsVolume, volume => settings.EffectsVolume = volume);

            FullScreen = ui.Group(AddRow(ui, 2, "Повний екран"), "Toggle")
                .Place(RightMiddle, RowPadding, 0f, UiToggle.Width, UiToggle.Height)
                .gameObject.AddComponent<UiToggle>();
            FullScreen.Init(ui, DisplayMode.IsFullScreen, DisplayMode.SetFullScreen);
        }

        // Режим могли змінити й поза панеллю, через Alt+Enter.
        private void OnEnable()
        {
            if (FullScreen != null)
                FullScreen.Set(DisplayMode.IsFullScreen);
        }

        private VolumeSlider AddSlider(UiFactory ui, int index, string caption, float volume, Action<float> onChange)
        {
            var slider = ui.Group(AddRow(ui, index, caption), "Volume")
                .Place(RightMiddle, RowPadding, 0f, VolumeSlider.Width, VolumeSlider.Height)
                .gameObject.AddComponent<VolumeSlider>();
            slider.Init(ui, volume, onChange);
            return slider;
        }

        private Transform AddRow(UiFactory ui, int index, string caption)
        {
            var row = ui.FramedPanel(transform, "Row" + (index + 1), Palette.Panel)
                .PlaceRow(RowsTop + index * RowStep, RowHeight).transform;
            ui.Label(row, "Caption", caption, 20f, Palette.Text).Stretch(RowPadding);
            return row;
        }
    }
}
