using System;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Вікно кінця рівня. Зірки й статистика з'являться в кроці 7 плану етапу 2.</summary>
    public sealed class ResultScreen : MonoBehaviour
    {
        private const float Width = 620f;
        private const float Height = 232f;
        private const float Padding = 32f;
        private const float ButtonHeight = 52f;

        private TMP_Text _title;
        private TMP_Text _details;

        public bool IsVisible => gameObject.activeSelf;
        public string Title => _title.text;
        public UiButton RestartButton { get; private set; }

        public void Init(UiFactory ui, Action restart)
        {
            ui.Panel(transform, "Shade", Palette.Shade, blocksClicks: true).Stretch();
            var window = ui.Panel(transform, "Window", Palette.Panel, ui.Shapes.Panel)
                .Place(Vector2.one * 0.5f, 0f, 0f, Width, Height).transform;
            ui.Panel(window, "Frame", Palette.Line, ui.Shapes.BoldFrame).Stretch();

            _title = ui.Label(window, "Title", string.Empty, 42f, Palette.Text, true, TextAlignmentOptions.Center)
                .PlaceRow(Padding, 50f);
            _details = ui.Label(window, "Details", string.Empty, 18f, Palette.TextMuted, align: TextAlignmentOptions.Center)
                .PlaceRow(Padding + 54f, 26f);
            RestartButton = ui.Button(window, "Restart", "Перезапустити", 19f, restart, ButtonStyle.Primary)
                .PlaceRow(Height - Padding - ButtonHeight, ButtonHeight, Padding, Padding);

            gameObject.SetActive(false);
        }

        public void Show(bool isVictory, int wave)
        {
            _title.text = isVictory ? "Перемога" : "Поразка";
            _title.color = isVictory ? Palette.Player : Palette.Swarm;
            _details.text = isVictory ? $"Ядро вистояло всі {wave} хвиль" : $"Рій знищив Ядро на хвилі {wave}";
            gameObject.SetActive(true);
        }
    }
}
