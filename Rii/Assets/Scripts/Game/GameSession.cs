using System;
using System.Collections.Generic;
using System.Linq;
using Rii.Adaptation;
using Rii.Audio;
using Rii.Economy;
using Rii.Game.Audio;
using Rii.Game.Config;
using Rii.Game.Debugging;
using Rii.Game.Effects;
using Rii.Game.Enemies;
using Rii.Game.Grid;
using Rii.Game.Input;
using Rii.Game.Navigation;
using Rii.Game.Towers;
using Rii.Game.UI;
using Rii.Game.Visual;
using Rii.Game.Waves;
using Rii.Grid;
using Rii.Navigation;
using Rii.Session;
using Rii.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rii.Game
{
    /// <summary>
    /// Корінь композиції сцени: створює логіку рівня й під'єднує до неї подання.
    /// Перезавантаження домену при вході в Play mode вимкнено, тому стан гри живе
    /// лише в екземплярах, а не в статичних полях.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] private LevelConfig level;
        [SerializeField] private WaveConfig waves;
        [SerializeField] private DirectorConfig director;
        [Tooltip("Порядок у магазині: клавіші 1–4")]
        [SerializeField] private TowerConfig[] towers;
        [SerializeField] private EnemyConfig[] enemies;
        [Tooltip("Без теми рівень працює, але інтерфейсу немає")]
        [SerializeField] private UiTheme theme;
        [Tooltip("Без банку звуків рівень працює, але мовчить")]
        [SerializeField] private SoundBank sounds;

        private ShapeFactory _shapes;
        private Difficulty? _configuredDifficulty;
        private WaveObserver _observer;
        private RewardBonus _rewardBonus;

        public LevelConfig Level => level;
        /// <summary>Вежі в порядку магазину й клавіш 1–4.</summary>
        public IReadOnlyList<TowerConfig> TowerConfigs => towers;

        public IReadOnlyList<EnemyConfig> EnemyConfigs => enemies;
        /// <summary>Складність із налаштувань гравця: від неї залежить бюджет хвиль.</summary>
        public Difficulty Difficulty { get; private set; }

        public GridMap Grid { get; private set; }
        public Navigator Navigator { get; private set; }
        public Wallet Wallet { get; private set; }
        public CoreLives Lives { get; private set; }
        public GameEvents Events { get; private set; }
        public SessionStats Stats { get; private set; }
        public GameSettings Settings { get; private set; }

        public GridView GridView { get; private set; }
        public CellHighlighter Highlighter { get; private set; }
        public RoutePreview RoutePreview { get; private set; }
        public TowerBuilder TowerBuilder { get; private set; }
        public TowerInspector Inspector { get; private set; }
        public RangeIndicator RangeIndicator { get; private set; }
        public EnemyRegistry Enemies { get; private set; }
        public EnemySpawner Spawner { get; private set; }
        public WaveCycle Waves { get; private set; }
        public WaveRunner WaveRunner { get; private set; }
        public Director Director { get; private set; }
        public DirectorJournal Journal { get; private set; }
        public MixPlanner Planner { get; private set; }
        public GameSpeed Speed { get; private set; }

        public LevelEffects Effects { get; private set; }

        /// <summary>Звук рівня; null, якщо банку звуків не задано.</summary>
        public SoundPlayer Sounds { get; private set; }

        /// <summary>Інтерфейс рівня; null, якщо теми не задано.</summary>
        public Hud Hud { get; private set; }

        /// <summary>Теплокарта й журнал за клавішею F3; null, якщо теми не задано.</summary>
        public DebugLayer DebugLayer { get; private set; }

        /// <summary>Прогнозований маршрут Біта від входу до Ядра або null, якщо прохід закрито.</summary>
        public IReadOnlyList<Vector2Int> Route { get; private set; }

        /// <summary>Чим прогнозований маршрут відрізняється від найкоротшого.</summary>
        public RouteTrend RouteTrend { get; private set; }

        /// <summary>Прогноз маршруту перераховано.</summary>
        public event Action RouteChanged;

        /// <summary>Перераховує прогноз маршруту й оновлює пунктир.</summary>
        public void RefreshRoute()
        {
            Route = Navigator.FindPathFromEntrance(EnemyConfigOf(EnemyKind.Bit).DangerWeight);
            RouteTrend = Route == null
                ? RouteTrend.Shortest
                : RouteTrends.Describe(Route, Navigator.FindPathFromEntrance(caution: 0f));
            RoutePreview.Show(Route);
            RouteChanged?.Invoke();
        }

        public EnemyConfig EnemyConfigOf(EnemyKind kind) => enemies.First(config => config.Kind == kind);

        /// <summary>Починає рівень заново.</summary>
        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        public void ExitToMenu() => SceneManager.LoadScene(MainMenu.SceneName);

        /// <summary>
        /// Задає конфіги з коду, без сцени. Викликати до Awake, тобто поки об'єкт неактивний.
        /// </summary>
        public void Configure(LevelConfig levelConfig, WaveConfig waveConfig, DirectorConfig directorConfig,
            TowerConfig[] towerConfigs, EnemyConfig[] enemyConfigs,
            Difficulty difficulty = Difficulty.Normal)
        {
            if (Grid != null)
                throw new InvalidOperationException("Сесію вже запущено: конфіги треба задати до активації об'єкта");

            level = levelConfig;
            waves = waveConfig;
            director = directorConfig;
            towers = towerConfigs;
            enemies = enemyConfigs;
            _configuredDifficulty = difficulty;
        }

        private void Awake()
        {
            if (level == null || waves == null || director == null || !IsFilled(towers) || !IsFilled(enemies))
            {
                Debug.LogError("GameSession: не задано один із конфігів: рівень, хвилі, Директор, вежі або вороги. Зберіть сцену через меню Rii → Зібрати сцени.", this);
                enabled = false;
                return;
            }

            var camera = Camera.main;
            if (camera == null)
            {
                Debug.LogError("GameSession: у сцені немає камери з тегом MainCamera.", this);
                enabled = false;
                return;
            }

            Settings = new GameSettings(new PlayerPrefsStore());
            Difficulty = _configuredDifficulty ?? Settings.Difficulty;
            Grid = new GridMap(level.Width, level.Height, level.Entrance, level.Core);
            Navigator = new Navigator(Grid);
            Wallet = new Wallet(level.StartGoldFor(Difficulty));
            Lives = new CoreLives(level.CoreLives);
            Events = new GameEvents();
            Stats = new SessionStats(Events);
            Enemies = new EnemyRegistry();
            _shapes = new ShapeFactory();

            GridView = CreateChild<GridView>("Grid");
            GridView.Build(Grid, _shapes);

            Highlighter = CreateChild<CellHighlighter>("CellHighlighter");
            Highlighter.Init(Grid, camera, _shapes);

            RoutePreview = CreateChild<RoutePreview>("RoutePreview");
            RoutePreview.Init(_shapes);

            TowerBuilder = CreateChild<TowerBuilder>("Towers");
            TowerBuilder.Init(Grid, Wallet, Events, Enemies, _shapes, Highlighter);

            Inspector = new TowerInspector(TowerBuilder, Wallet, Events);

            RangeIndicator = CreateChild<RangeIndicator>("RangeIndicator");
            RangeIndicator.Init(Highlighter, TowerBuilder, Inspector, _shapes);

            Spawner = CreateChild<EnemySpawner>("Enemies");
            _rewardBonus = new RewardBonus();
            Spawner.Init(Navigator, Wallet, _rewardBonus, Lives, Events, Enemies, _shapes);

            Effects = CreateChild<LevelEffects>("Effects");
            Effects.Init(Events, EnemyConfigOf, _shapes);

            var rules = waves.ToRules();
            Director = new Director(director.ToRules(), Difficulty);
            Journal = new DirectorJournal();
            Planner = new MixPlanner(rules, () => Director.Demand,
                enemies.ToDictionary(config => config.Kind, config => config.Price), waves.Mix, waves.BossWave);
            Waves = new WaveCycle(rules, Planner, Wallet, Lives);
            _observer = new WaveObserver(Events, Lives, Waves, kind => EnemyConfigOf(kind).Health,
                () => TowerBuilder.Towers.Sum(tower => tower.Stats.DamagePerSecond));
            Waves.PhaseChanged += OnPhaseChanged;
            Waves.WaveEnded += OnWaveEnded;
            WaveRunner = CreateChild<WaveRunner>("Waves");
            WaveRunner.Init(Waves, Spawner, enemies);

            Speed = new GameSpeed();
            Speed.Changed += ApplySpeed;

            CreateChild<LevelInput>("Input").Init(towers, TowerBuilder, Inspector, Highlighter, Waves, Speed, OnEscape);

#if UNITY_EDITOR
            CreateChild<DebugKeys>("DebugKeys").Init(Wallet, Enemies);
            Journal.Added += DirectorLog.Write;
#endif
            RefreshRoute();
            if (theme != null)
            {
                Hud = CreateChild<Hud>("Hud");
                Hud.Init(this, theme, camera, _shapes);
                Highlighter.IsCovered = Hud.Canvas.IsCovered;
                DebugLayer = CreateChild<DebugLayer>("DebugLayer");
                DebugLayer.Init(this, theme, _shapes);
            }

            if (sounds != null)
                AddSounds();

            Events.TowerPlaced += OnFieldChanged;
            Events.TowerSold += OnFieldChanged;
            Events.EnemyDamaged += OnEnemyDamaged;

            var fitter = camera.GetComponent<CameraFitter>();
            if (fitter == null)
                fitter = camera.gameObject.AddComponent<CameraFitter>();
            fitter.Init(Grid);
        }

        private void OnDestroy()
        {
            if (Events != null)
            {
                Events.TowerPlaced -= OnFieldChanged;
                Events.TowerSold -= OnFieldChanged;
                Events.EnemyDamaged -= OnEnemyDamaged;
            }
            // Наступна сцена має початися зі звичайною швидкістю.
            if (Speed != null)
            {
                Speed.Changed -= ApplySpeed;
                Time.timeScale = 1f;
            }
            _shapes?.Dispose();
        }

        private void AddSounds()
        {
            Sounds = CreateChild<SoundPlayer>("Sounds");
            Sounds.Init(sounds, Settings, sounds.GameMusic);
            Sounds.gameObject.AddComponent<LevelSounds>().Init(Sounds, sounds, Events, Lives, Waves, Director);
            if (Hud != null)
                Hud.ButtonClicked += () => Sounds.Play(SoundId.Click);
        }

        private void OnEscape()
        {
            var isSettingsOpen = Hud != null && Hud.Pause.IsSettingsOpen;
            switch (EscapeRule.Decide(isSettingsOpen, Speed.IsPaused,
                TowerBuilder.Selected != null || Inspector.Current != null, Waves.IsFinished))
            {
                case EscapeAction.CloseSettings:
                    Hud.Pause.CloseSettings();
                    break;
                case EscapeAction.Resume:
                    Speed.SetPaused(false);
                    break;
                case EscapeAction.Deselect:
                    TowerBuilder.Deselect();
                    Inspector.Close();
                    break;
                case EscapeAction.Pause:
                    Speed.SetPaused(true);
                    break;
            }
        }

        private void ApplySpeed() => Time.timeScale = Speed.Scale;

        // Стін стало більше або менше: прогноз і всі вороги на полі шукають шлях заново.
        private void OnFieldChanged(Vector2Int cell, TowerKind kind)
        {
            RefreshRoute();
            Enemies.RerouteAll(Navigator);
        }

        private void OnEnemyDamaged(EnemyDamage damage) => Navigator.Danger.Record(damage.Cell, damage.Amount);

        // Хід Рою: план наступної хвилі ще не складено.
        private void OnWaveEnded(int wave)
        {
            Navigator.Danger.EndWave();
            RefreshRoute();

            // Після останньої хвилі готувати вже нічого.
            if (wave == Waves.TotalWaves)
                return;

            Director.Consider(_observer.Report());
            _rewardBonus.Percent = Director.RewardBonusPercent;
            Journal.Record(Director, Planner.Purchases(wave + 1));
        }

        private void OnPhaseChanged(WavePhase phase)
        {
            if (Waves.IsFinished)
                FreezeField();
        }

        // Рівень закінчено: вороги й вежі завмирають, будувати більше не можна.
        private void FreezeField()
        {
            Inspector.Close();
            TowerBuilder.IsLocked = true;
            foreach (var enemy in Enemies.Alive)
                enemy.enabled = false;
            foreach (var tower in TowerBuilder.Towers)
                tower.enabled = false;
        }

        private static bool IsFilled<T>(T[] configs) where T : ScriptableObject =>
            configs != null && configs.Length > 0 && configs.All(config => config != null);

        private T CreateChild<T>(string childName) where T : Component
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
