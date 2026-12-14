using System;
using Rii.Economy;
using Rii.Game.Visual;
using Rii.Session;
using Rii.Waves;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>
    /// Інтерфейс рівня за макетом docs/mockups/etap-2.pen: зверху золото, життя, хвиля й таймер,
    /// знизу магазин і керування хвилею, праворуч наміри Рою й підказки.
    /// </summary>
    public sealed class Hud : MonoBehaviour
    {
        private const float BottomPadding = 12f;
        private const float ActionsWidth = 224f;
        private const float SidePadding = 16f;
        private const float ShopGap = 24f;
        private const float SmallButtonWidth = 108f;
        private const float SidePanelTop = 20f;
        private const float HintHeight = 124f;

        private UiFactory _ui;
        private Wallet _wallet;
        private CoreLives _lives;
        private WaveCycle _waves;
        private GameSpeed _speed;

        private TMP_Text _gold;
        private TMP_Text _livesLeft;
        private TMP_Text _wave;
        private TMP_Text _phase;
        private TMP_Text _counter;
        private int _shownCounter = -1;

        public string GoldText => _gold.text;
        public string LivesText => _livesLeft.text;
        public string WaveText => _wave.text;
        public string PhaseText => _phase.text;

        /// <summary>Таймер будівництва або кількість ворогів під час атаки.</summary>
        public string CounterText => _counter.text;

        /// <summary>Натиснуто будь-яку кнопку рівня.</summary>
        public event Action ButtonClicked;

        public UiCanvas Canvas { get; private set; }
        public ShopPanel Shop { get; private set; }
        public TowerPanel Tower { get; private set; }
        public IntentPanel Intents { get; private set; }
        public HintBar Hint { get; private set; }
        /// <summary>Журнал Директора; його показує шар F3.</summary>
        public JournalPanel Journal { get; private set; }
        public PauseMenu Pause { get; private set; }
        public ResultScreen Result { get; private set; }
        public UiButton StartWaveButton { get; private set; }
        public UiButton FastButton { get; private set; }
        public UiButton PauseButton { get; private set; }

        public void Init(GameSession session, UiTheme theme, Camera camera, ShapeFactory towerShapes)
        {
            _ui = new UiFactory(theme);
            _ui.Clicked += () => ButtonClicked?.Invoke();
            _wallet = session.Wallet;
            _lives = session.Lives;
            _waves = session.Waves;
            _speed = session.Speed;

            Canvas = _ui.Group(transform, "Canvas").gameObject.AddComponent<UiCanvas>();
            Canvas.Init(camera);

            var root = Canvas.transform;
            // Журнал і панель вежі першими, щоб решта інтерфейсу лежала поверх них.
            Journal = _ui.Group(root, "Journal")
                .Place(Vector2.zero, HudLayout.ScreenMargin + 2f, HudLayout.BottomBar + 26f, JournalPanel.Width, JournalPanel.Height)
                .gameObject.AddComponent<JournalPanel>();
            Journal.Init(_ui, session.Journal);
            Tower = _ui.Group(root, "TowerPanel").Stretch().gameObject.AddComponent<TowerPanel>();
            Tower.Init(_ui, session.Inspector, _wallet, camera);
            BuildSidePanel(root, session);
            BuildTopBar(root);
            BuildBottomBar(root, session, towerShapes);
            Result = _ui.Group(root, "Result").Stretch().gameObject.AddComponent<ResultScreen>();
            Result.Init(_ui, session);
            Pause = _ui.Group(root, "PauseMenu").Stretch().gameObject.AddComponent<PauseMenu>();
            Pause.Init(_ui, session.Settings, () => _speed.SetPaused(false), session.Restart, session.ExitToMenu);

            _wallet.Changed += ShowGold;
            _lives.Changed += ShowLives;
            _waves.PhaseChanged += ShowPhase;
            _speed.Changed += ShowSpeed;
            ShowGold(_wallet.Gold);
            ShowLives(_lives.Current);
            ShowPhase(_waves.Phase);
            ShowSpeed();
        }

        private void OnDestroy()
        {
            if (_ui == null)
                return;

            _wallet.Changed -= ShowGold;
            _lives.Changed -= ShowLives;
            _waves.PhaseChanged -= ShowPhase;
            _speed.Changed -= ShowSpeed;
            _ui.Dispose();
        }

        private void Update()
        {
            if (_waves != null)
                ShowCounter();
        }

        private void BuildTopBar(Transform root)
        {
            var bar = _ui.Panel(root, "TopBar", Palette.Panel, blocksClicks: true).PlaceRow(0f, HudLayout.TopBar).transform;
            _ui.Panel(bar, "Line", Palette.Line).Stretch(top: HudLayout.TopBar - 1f);

            var resources = TopRow(bar, "Resources", TextAnchor.MiddleLeft);
            _ui.RowIcon(resources, "Coin", _ui.Shapes.Coin, Palette.Gold, 22f);
            _gold = _ui.Label(resources, "Gold", string.Empty, 24f, Palette.Gold, true);
            _ui.Group(resources, "Gap").gameObject.AddComponent<LayoutElement>().preferredWidth = 8f;
            _ui.RowIcon(resources, "Heart", _ui.Shapes.Heart, Palette.Player, 24f);
            _livesLeft = _ui.Label(resources, "Lives", string.Empty, 24f, Palette.Text, true);

            var wave = TopRow(bar, "Wave", TextAnchor.MiddleCenter);
            _ui.Label(wave, "Caption", "Хвиля", 18f, Palette.TextMuted);
            _wave = _ui.Label(wave, "Number", string.Empty, 24f, Palette.Text, true);

            var phase = TopRow(bar, "Phase", TextAnchor.MiddleRight);
            _phase = _ui.Label(phase, "Caption", string.Empty, 18f, Palette.TextMuted);
            _counter = _ui.Label(phase, "Counter", string.Empty, 24f, Palette.Text, true);
        }

        private Transform TopRow(Transform bar, string rowName, TextAnchor align) =>
            _ui.Row(bar, rowName, 10f, align).Stretch(HudLayout.ScreenMargin, 0f, HudLayout.ScreenMargin).transform;

        private void BuildSidePanel(Transform root, GameSession session)
        {
            var side = _ui.Panel(root, "SidePanel", Palette.Panel, blocksClicks: true).rectTransform;
            side.anchorMin = new Vector2(1f, 0f);
            side.anchorMax = Vector2.one;
            side.offsetMin = new Vector2(-HudLayout.SidePanel, HudLayout.BottomBar);
            side.offsetMax = new Vector2(0f, -HudLayout.TopBar);
            _ui.Panel(side, "Line", Palette.Line).Stretch(right: HudLayout.SidePanel - 1f);

            Intents = _ui.Group(side, "Intents").Stretch(SidePadding, SidePanelTop, SidePadding)
                .gameObject.AddComponent<IntentPanel>();
            Intents.Init(_ui, session);

            Hint = _ui.Group(side, "Hint")
                .Place(new Vector2(0.5f, 0f), 0f, 20f, HudLayout.SidePanel - 2f * SidePadding, HintHeight)
                .gameObject.AddComponent<HintBar>();
            Hint.Init(_ui);
        }

        private void BuildBottomBar(Transform root, GameSession session, ShapeFactory towerShapes)
        {
            var bar = _ui.Panel(root, "BottomBar", Palette.Panel, blocksClicks: true).rectTransform;
            bar.anchorMin = Vector2.zero;
            bar.anchorMax = new Vector2(1f, 0f);
            bar.offsetMin = Vector2.zero;
            bar.offsetMax = new Vector2(0f, HudLayout.BottomBar);
            _ui.Panel(bar, "Line", Palette.Line).Stretch(bottom: HudLayout.BottomBar - 1f);

            Shop = _ui.Group(bar, "Shop")
                .Stretch(HudLayout.ScreenMargin, BottomPadding, ActionsWidth + SidePadding + ShopGap, BottomPadding)
                .gameObject.AddComponent<ShopPanel>();
            Shop.Init(session.TowerConfigs, _wallet, session.TowerBuilder, _ui, towerShapes);

            var actions = _ui.Group(bar, "Actions")
                .Place(new Vector2(1f, 0f), SidePadding, BottomPadding, ActionsWidth, HudLayout.BottomBar - 2f * BottomPadding);
            StartWaveButton = _ui.Button(actions, "StartWave", string.Empty, 19f, _waves.StartWaveNow).PlaceRow(0f, 48f);
            FastButton = _ui.Button(actions, "Fast", "×2", 18f, _speed.ToggleFast)
                .Place(Vector2.zero, 0f, 0f, SmallButtonWidth, 40f);
            PauseButton = _ui.Button(actions, "Pause", string.Empty, 18f, () => _speed.SetPaused(true))
                .Place(new Vector2(1f, 0f), 0f, 0f, SmallButtonWidth, 40f);
            AddPauseBar(-4.5f);
            AddPauseBar(4.5f);
        }

        private void AddPauseBar(float x) =>
            _ui.Panel(PauseButton.transform, "Bar", Palette.Text)
                .Place(Vector2.one * 0.5f, x, 0f, 5f, 16f);

        private void ShowGold(int gold) => _gold.text = gold.ToString();

        private void ShowLives(int lives) => _livesLeft.text = lives.ToString();

        private void ShowSpeed()
        {
            FastButton.SetStyle(_speed.IsFast ? ButtonStyle.Active : ButtonStyle.Normal);
            if (Pause.IsVisible != _speed.IsPaused)
                Pause.SetVisible(_speed.IsPaused);
        }

        private void ShowPhase(WavePhase phase)
        {
            _wave.text = $"{_waves.Wave} / {_waves.TotalWaves}";
            _phase.text = CaptionOf(phase);

            var isBuild = phase == WavePhase.Build;
            StartWaveButton.SetStyle(isBuild ? ButtonStyle.Primary : ButtonStyle.Disabled);
            StartWaveButton.Text = isBuild ? "Почати хвилю" : "Хвиля йде";

            _shownCounter = -1;
            ShowCounter();

            Hint.ShowFor(_waves.Wave);
            if (_waves.IsFinished)
                Result.Show(phase == WavePhase.Victory);
        }

        private void ShowCounter()
        {
            if (_waves.IsFinished)
            {
                _counter.text = string.Empty;
                return;
            }

            var isBuild = _waves.Phase == WavePhase.Build;
            var value = isBuild ? Mathf.CeilToInt(_waves.BuildTimeLeft) : _waves.EnemiesLeft;
            if (value == _shownCounter)
                return;

            _shownCounter = value;
            _counter.text = isBuild ? $"{value / 60}:{value % 60:00}" : value.ToString();
        }

        private static string CaptionOf(WavePhase phase)
        {
            switch (phase)
            {
                case WavePhase.Build: return "Підготовка";
                case WavePhase.Attack: return "Атака, ворогів";
                case WavePhase.Victory: return "Перемога";
                default: return "Поразка";
            }
        }
    }
}
