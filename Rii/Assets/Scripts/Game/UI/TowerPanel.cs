using System;
using System.Globalization;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Towers;
using Rii.Game.Visual;
using Rii.Grid;
using TMPro;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>
    /// Панель поставленої вежі за макетом docs/mockups/etap-4.pen: рівень, що дасть покращення,
    /// його ціна й золото за продаж. Спливає біля вежі й не виходить за поле.
    /// </summary>
    public sealed class TowerPanel : MonoBehaviour
    {
        public const float Width = 248f;

        private const float Padding = 14f;
        private const float UpgradeTop = 80f;
        private const float ButtonHeight = 40f;
        private const float ButtonStep = 52f;
        private const float MaxNoteHeight = 20f;
        private const float MaxNoteStep = 32f;
        // Від центра вежі до краю панелі, у клітинках.
        private const float TowerGap = 0.6f;
        private const float FieldMargin = 8f;

        private static readonly Vector2 Center = Vector2.one * 0.5f;
        private static readonly NumberFormatInfo Comma = new NumberFormatInfo { NumberDecimalSeparator = "," };

        private TowerInspector _inspector;
        private Wallet _wallet;
        private Camera _camera;
        private RectTransform _panel;
        private RectTransform _area;
        private TMP_Text _title;
        private TMP_Text _level;
        private TMP_Text _parameter;
        private TMP_Text _now;
        private TMP_Text _next;
        private GameObject _arrow;
        private GameObject _maxNote;

        public bool IsVisible => _panel.gameObject.activeSelf;
        public string Title => _title.text;
        public string LevelText => _level.text;

        /// <summary>Наприклад: «Шкода 10 → 14», на останньому рівні — «Шкода 18».</summary>
        public string StatText => _next.gameObject.activeSelf
            ? $"{_parameter.text} {_now.text} → {_next.text}"
            : $"{_parameter.text} {_now.text}";

        public PricedButton UpgradeButton { get; private set; }
        public PricedButton SellButton { get; private set; }

        /// <summary>Прямокутник панелі на полотні.</summary>
        public RectTransform Rect => _panel;

        /// <summary>Місце, у межах якого панель може з'явитися: поле без верхньої, нижньої та правої панелей.</summary>
        public RectTransform Area => _area;

        public void Init(UiFactory ui, TowerInspector inspector, Wallet wallet, Camera camera)
        {
            _inspector = inspector;
            _wallet = wallet;
            _camera = camera;

            _area = ui.Group(transform, "Area")
                .Stretch(FieldMargin, HudLayout.TopBar + FieldMargin, HudLayout.SidePanel + FieldMargin, HudLayout.BottomBar + FieldMargin);
            var fill = ui.Panel(_area, "Panel", Palette.Panel, ui.Shapes.Panel, blocksClicks: true);
            _panel = fill.rectTransform;
            ui.Panel(_panel, "Frame", Palette.Player, ui.Shapes.Frame).Stretch();

            _title = ui.Label(_panel, "Title", string.Empty, 18f, Palette.Text, true).PlaceRow(Padding, 24f, Padding, Padding);
            _level = ui.Label(_panel, "Level", string.Empty, 14f, Palette.TextMuted, align: TextAlignmentOptions.Right)
                .PlaceRow(Padding, 24f, Padding, Padding);

            var stat = ui.Row(_panel, "Stat", 8f, TextAnchor.MiddleLeft).PlaceRow(48f, 24f, Padding, Padding).transform;
            _parameter = ui.Label(stat, "Parameter", string.Empty, 15f, Palette.TextMuted);
            _now = ui.Label(stat, "Now", string.Empty, 17f, Palette.Text, true);
            var arrow = ui.RowIcon(stat, "Arrow", ui.Shapes.Arrow, Palette.TextMuted, 14f);
            // Та сама стрілка, що на кнопці «Назад», тільки вперед.
            arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
            _arrow = arrow.gameObject;
            _next = ui.Label(stat, "Next", string.Empty, 17f, Palette.Player, true);

            _maxNote = ui.Label(_panel, "MaxNote", "Найвищий рівень", 15f, Palette.TextMuted)
                .PlaceRow(UpgradeTop, MaxNoteHeight, Padding, Padding).gameObject;
            UpgradeButton = AddButton(ui, "Upgrade", "Покращити", "U", () => _inspector.TryUpgrade());
            SellButton = AddButton(ui, "Sell", "Продати", "S", () => _inspector.TrySell());

            _inspector.Changed += Refresh;
            _wallet.Changed += OnGoldChanged;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_inspector == null)
                return;

            _inspector.Changed -= Refresh;
            _wallet.Changed -= OnGoldChanged;
        }

        // Після CameraFitter: розмір вікна міг змінитися.
        private void LateUpdate()
        {
            if (_inspector?.Current != null)
                MoveToTower(_inspector.Current);
        }

        private PricedButton AddButton(UiFactory ui, string buttonName, string caption, string key, Action onClick)
        {
            var button = ui.Group(_panel, buttonName).gameObject.AddComponent<PricedButton>();
            button.Init(ui, caption, key, onClick);
            return button;
        }

        private void OnGoldChanged(int gold) => Refresh();

        private void Refresh()
        {
            var tower = _inspector.Current;
            _panel.gameObject.SetActive(tower != null);
            if (tower == null)
                return;

            var level = tower.Level;
            _title.text = tower.Config.DisplayName;
            _level.text = $"рівень {level.Current} з {TowerLevel.Max}";
            _parameter.text = ParameterOf(tower.Config);
            _now.text = ValueOf(tower.Config, tower.Stats);
            _next.text = level.IsMax ? string.Empty : ValueOf(tower.Config, tower.Config.At(level.Current + 1));
            _next.gameObject.SetActive(!level.IsMax);
            _arrow.SetActive(!level.IsMax);

            _maxNote.SetActive(level.IsMax);
            UpgradeButton.gameObject.SetActive(!level.IsMax);
            UpgradeButton.Show(level.UpgradeCost.ToString(),
                _inspector.CanUpgrade ? ButtonStyle.Primary : ButtonStyle.Disabled);
            SellButton.Show("+" + level.Refund, ButtonStyle.Normal);

            var sellTop = UpgradeTop + (level.IsMax ? MaxNoteStep : ButtonStep);
            UpgradeButton.PlaceRow(UpgradeTop, ButtonHeight, Padding, Padding);
            SellButton.PlaceRow(sellTop, ButtonHeight, Padding, Padding);
            _panel.anchorMin = _panel.anchorMax = _panel.pivot = Center;
            _panel.sizeDelta = new Vector2(Width, sellTop + ButtonHeight + Padding);
            MoveToTower(tower);
        }

        // Праворуч від вежі, а якщо там тісно — ліворуч.
        private void MoveToTower(Tower tower)
        {
            var center = CellMath.CellCenter(tower.Cell);
            var bounds = _area.rect;
            var half = _panel.sizeDelta * 0.5f;

            var x = ToArea(center + Vector2.right * TowerGap).x + half.x;
            if (x + half.x > bounds.xMax)
                x = ToArea(center + Vector2.left * TowerGap).x - half.x;
            var y = ToArea(center).y;

            _panel.anchoredPosition = new Vector2(
                Mathf.Clamp(x, bounds.xMin + half.x, bounds.xMax - half.x) - bounds.center.x,
                Mathf.Clamp(y, bounds.yMin + half.y, bounds.yMax - half.y) - bounds.center.y);
        }

        private Vector2 ToArea(Vector2 world)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, _camera.WorldToScreenPoint(world), _camera, out var point);
            return point;
        }

        private static string ParameterOf(TowerConfig config)
        {
            switch (config.Kind)
            {
                case TowerKind.Lag: return "Сповільнення";
                case TowerKind.Miner: return $"Золото за {Number(config.IncomeInterval)} с";
                default: return "Шкода";
            }
        }

        private static string ValueOf(TowerConfig config, TowerStats stats)
        {
            switch (config.Kind)
            {
                case TowerKind.Lag: return Mathf.RoundToInt(stats.Slow * 100f) + "%";
                case TowerKind.Miner: return stats.Income.ToString();
                default: return Number(stats.Damage);
            }
        }

        private static string Number(float value) => value.ToString("0.#", Comma);
    }
}
