using System;
using Rii.Game.Visual;
using Rii.Session;
using TMPro;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Вікно паузи; налаштування відкриваються на його місці.</summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        private const float Width = 400f;
        private const float Height = 376f;
        private const float Padding = 32f;
        private const float TitleTop = 34f;
        private const float ButtonsTop = 100f;
        private const float ButtonHeight = 52f;
        private const float ButtonStep = 64f;

        private static readonly Vector2 Center = Vector2.one * 0.5f;

        private GameObject _buttons;
        private GameObject _settings;

        public bool IsVisible => gameObject.activeSelf;
        public bool IsSettingsOpen => IsVisible && _settings.activeSelf;

        public UiButton ResumeButton { get; private set; }
        public UiButton RestartButton { get; private set; }
        public UiButton SettingsButton { get; private set; }
        public UiButton MenuButton { get; private set; }
        public SettingsPanel Settings { get; private set; }

        public void Init(UiFactory ui, GameSettings settings, Action resume, Action restart, Action exitToMenu)
        {
            ui.Panel(transform, "Shade", Palette.Shade, blocksClicks: true).Stretch();

            var window = ui.Window(transform, "Window", Palette.Panel, out _).Place(Center, 0f, 0f, Width, Height);
            _buttons = window.gameObject;
            ui.Label(window.transform, "Title", "Пауза", 36f, Palette.Text, true, TextAlignmentOptions.Center)
                .PlaceRow(TitleTop, 44f);
            ResumeButton = AddButton(ui, 0, "Продовжити", resume, ButtonStyle.Primary);
            RestartButton = AddButton(ui, 1, "Перезапустити", restart);
            SettingsButton = AddButton(ui, 2, "Налаштування", () => ShowSettings(true));
            MenuButton = AddButton(ui, 3, "В меню", exitToMenu);

            // Рядки налаштувань того самого кольору, що й вікно паузи, тому тут тло темніше.
            var frame = ui.Window(transform, "SettingsWindow", Palette.Background, out _)
                .Place(Center, 0f, 0f, SettingsPanel.Width + 2f * Padding, SettingsPanel.Height + 2f * Padding);
            _settings = frame.gameObject;
            Settings = ui.Group(frame.transform, "Settings").Stretch(Padding, Padding, Padding, Padding)
                .gameObject.AddComponent<SettingsPanel>();
            Settings.Init(ui, settings, CloseSettings);

            SetVisible(false);
        }

        /// <summary>Пауза завжди відкривається зі своїх кнопок, а не з налаштувань.</summary>
        public void SetVisible(bool isVisible)
        {
            ShowSettings(false);
            gameObject.SetActive(isVisible);
        }

        public void CloseSettings() => ShowSettings(false);

        private void ShowSettings(bool isOpen)
        {
            _settings.SetActive(isOpen);
            _buttons.SetActive(!isOpen);
        }

        private UiButton AddButton(UiFactory ui, int index, string text, Action onClick,
            ButtonStyle style = ButtonStyle.Normal) =>
            ui.Button(_buttons.transform, "Button" + (index + 1), text, 19f, onClick, style)
                .PlaceRow(ButtonsTop + index * ButtonStep, ButtonHeight, Padding, Padding);
    }
}
