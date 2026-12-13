using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Rii.Economy;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>
    /// Вікно кінця рівня: статистика й графік сили Рою, а за перемоги ще й зірки
    /// (GDD: «Перемога і поразка»).
    /// </summary>
    public sealed class ResultScreen : MonoBehaviour
    {
        private const float Width = 620f;
        private const float Height = 551f;
        private const float StarsHeight = 82f;
        private const float Padding = 32f;
        private const float StarSize = 62f;
        private const float StarStep = 76f;
        private const float RowsTop = 131f;
        private const float RowStep = 40f;
        private const float GraphTop = 313f;
        private const float ButtonWidth = 272f;
        private const float ButtonHeight = 52f;

        // «6 240», а не «6240» чи «6,240».
        private static readonly NumberFormatInfo Grouped = new NumberFormatInfo { NumberGroupSeparator = " " };

        private readonly List<TMP_Text> _values = new List<TMP_Text>();

        private UiFactory _ui;
        private GameSession _session;
        private RectTransform _window;
        private RectTransform _body;
        private Image _frame;
        private TMP_Text _title;
        private TMP_Text _details;

        public bool IsVisible => gameObject.activeSelf;
        public string Title => _title.text;

        /// <summary>Скільки зірок показано золотими; за поразки зірок немає зовсім.</summary>
        public int Stars { get; private set; }

        public string KillsText => _values[0].text;
        public string EarnedText => _values[1].text;
        public string SpentText => _values[2].text;
        public string BestTowerText => _values[3].text;

        public FactorGraph Graph { get; private set; }
        public UiButton RestartButton { get; private set; }
        public UiButton MenuButton { get; private set; }

        public void Init(UiFactory ui, GameSession session)
        {
            _ui = ui;
            _session = session;

            ui.Panel(transform, "Shade", Palette.Shade, blocksClicks: true).Stretch();
            _window = ui.Window(transform, "Window", Palette.Panel, out _frame).rectTransform;
            _body = ui.Group(_window, "Body");

            _title = ui.Label(_body, "Title", string.Empty, 42f, Palette.Text, true, TextAlignmentOptions.Center)
                .PlaceRow(34f, 50f);
            _details = ui.Label(_body, "Details", string.Empty, 18f, Palette.TextMuted, align: TextAlignmentOptions.Center)
                .PlaceRow(85f, 26f);

            AddRow("Вбито ворогів", Palette.Text);
            AddRow("Зароблено золота", Palette.Gold);
            AddRow("Витрачено золота", Palette.Gold);
            AddRow("Найкраща вежа", Palette.Text);

            Graph = ui.Group(_body, "Graph").PlaceRow(GraphTop, FactorGraph.Height, Padding, Padding)
                .gameObject.AddComponent<FactorGraph>();
            Graph.Init(ui, Width - 2f * Padding);

            RestartButton = ui.Button(_body, "Restart", "Перезапустити", 19f, session.Restart, ButtonStyle.Primary)
                .Place(Vector2.zero, Padding, Padding, ButtonWidth, ButtonHeight);
            MenuButton = ui.Button(_body, "Menu", "В меню", 19f, session.ExitToMenu)
                .Place(new Vector2(1f, 0f), Padding, Padding, ButtonWidth, ButtonHeight);

            gameObject.SetActive(false);
        }

        public void Show(bool isVictory)
        {
            var wave = _session.Waves.Wave;
            _title.text = isVictory ? "Перемога" : "Поразка";
            _title.color = _frame.color = isVictory ? Palette.Player : Palette.Swarm;
            _details.text = isVictory ? $"Ядро вистояло всі {wave} хвиль" : $"Рій знищив Ядро на хвилі {wave}";

            _values[0].text = Number(_session.Stats.Kills);
            _values[1].text = Number(_session.Wallet.TotalEarned);
            _values[2].text = Number(_session.Wallet.TotalSpent);
            _values[3].text = DescribeBestTower();
            Graph.Show(_session.Director.FactorByWave, _session.Director.Range, _session.Waves.TotalWaves);

            var top = isVictory ? StarsHeight : 0f;
            _window.Place(Vector2.one * 0.5f, 0f, 0f, Width, Height + top);
            _body.Stretch(top: top);
            if (isVictory)
                ShowStars(StarRating.For(_session.Lives.Current, _session.Lives.Max));

            gameObject.SetActive(true);
        }

        private void ShowStars(int earned)
        {
            Stars = earned;
            for (var i = 0; i < StarRating.Max; i++)
            {
                var isEarned = i < earned;
                var slot = _ui.Group(_window, "Star" + (i + 1))
                    .Place(new Vector2(0.5f, 1f), (i - (StarRating.Max - 1) * 0.5f) * StarStep, Padding, StarSize, StarSize);
                if (isEarned)
                    _ui.Panel(slot, "Halo", Palette.Gold, _ui.Shapes.Halo).Stretch(-StarSize / 3f, -StarSize / 3f, -StarSize / 3f, -StarSize / 3f);
                _ui.Panel(slot, "Fill", isEarned ? Palette.Gold : Palette.Cell, _ui.Shapes.Star).Stretch();
                if (!isEarned)
                    _ui.Panel(slot, "Frame", Palette.Line, _ui.Shapes.StarFrame).Stretch();
            }
        }

        private string DescribeBestTower()
        {
            if (!(_session.Stats.BestTower is { } kind))
                return "—";

            var config = _session.TowerConfigs.First(tower => tower.Kind == kind);
            return $"{config.DisplayName}, {Number(Mathf.RoundToInt(_session.Stats.DamageBy(kind)))} шкоди";
        }

        private void AddRow(string caption, Color valueColor)
        {
            var y = RowsTop + _values.Count * RowStep;
            if (_values.Count > 0)
                _ui.Panel(_body, "Line", Palette.Line).PlaceRow(y, 1f, Padding, Padding);

            var row = _ui.Group(_body, "Row" + (_values.Count + 1)).PlaceRow(y, RowStep, Padding, Padding);
            _ui.Label(row, "Caption", caption, 17f, Palette.TextMuted).Stretch();
            _values.Add(_ui.Label(row, "Value", string.Empty, 19f, valueColor, true, TextAlignmentOptions.Right).Stretch());
        }

        private static string Number(int value) => value.ToString("N0", Grouped);
    }
}
