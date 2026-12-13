using System;
using System.Collections.Generic;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Debugging;
using Rii.Game.Enemies;
using Rii.Game.Grid;
using Rii.Game.Navigation;
using Rii.Game.Towers;
using Rii.Game.Visual;
using Rii.Game.Waves;
using Rii.Grid;
using Rii.Navigation;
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
        [SerializeField] private TowerConfig laser;
        [SerializeField] private EnemyConfig bit;

        private ShapeFactory _shapes;

        public LevelConfig Level => level;
        public EnemyConfig Bit => bit;
        public GridMap Grid { get; private set; }
        public Wallet Wallet { get; private set; }
        public CoreLives Lives { get; private set; }
        public GameEvents Events { get; private set; }

        public GridView GridView { get; private set; }
        public CellHighlighter Highlighter { get; private set; }
        public RoutePreview RoutePreview { get; private set; }
        public TowerBuilder TowerBuilder { get; private set; }
        public RangeIndicator RangeIndicator { get; private set; }
        public EnemyRegistry Enemies { get; private set; }
        public EnemySpawner Spawner { get; private set; }
        public WaveCycle Waves { get; private set; }
        public WaveRunner WaveRunner { get; private set; }

        /// <summary>Прогнозований маршрут від входу до Ядра або null, якщо прохід закрито.</summary>
        public IReadOnlyList<Vector2Int> Route { get; private set; }

        /// <summary>Перераховує маршрут від входу до Ядра й оновлює пунктир.</summary>
        public void RefreshRoute()
        {
            Route = Pathfinder.FindPath(Grid, Grid.Entrance, Grid.Core);
            RoutePreview.Show(Route);
        }

        /// <summary>Починає рівень заново.</summary>
        public void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        /// <summary>
        /// Задає конфіги з коду, без сцени. Викликати до Awake, тобто поки об'єкт неактивний.
        /// </summary>
        public void Configure(LevelConfig levelConfig, WaveConfig waveConfig, TowerConfig laserConfig, EnemyConfig bitConfig)
        {
            if (Grid != null)
                throw new InvalidOperationException("Сесію вже запущено: конфіги треба задати до активації об'єкта");

            level = levelConfig;
            waves = waveConfig;
            laser = laserConfig;
            bit = bitConfig;
        }

        private void Awake()
        {
            if (level == null || waves == null || laser == null || bit == null)
            {
                Debug.LogError("GameSession: не задано один із конфігів: рівень, хвилі, Лазер або Біт. Зберіть сцену через меню Rii → Зібрати сцену прототипу.", this);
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

            Grid = new GridMap(level.Width, level.Height, level.Entrance, level.Core);
            Wallet = new Wallet(level.StartGold);
            Lives = new CoreLives(level.CoreLives);
            Events = new GameEvents();
            Enemies = new EnemyRegistry();
            _shapes = new ShapeFactory();

            GridView = CreateChild<GridView>("Grid");
            GridView.Build(Grid, _shapes);

            Highlighter = CreateChild<CellHighlighter>("CellHighlighter");
            Highlighter.Init(Grid, camera, _shapes);

            RoutePreview = CreateChild<RoutePreview>("RoutePreview");
            RoutePreview.Init(_shapes);

            TowerBuilder = CreateChild<TowerBuilder>("Towers");
            TowerBuilder.Init(Grid, Wallet, Events, Enemies, _shapes, Highlighter, laser);

            RangeIndicator = CreateChild<RangeIndicator>("RangeIndicator");
            RangeIndicator.Init(Highlighter, TowerBuilder, _shapes);

            Spawner = CreateChild<EnemySpawner>("Enemies");
            Spawner.Init(Grid, Wallet, Lives, Events, Enemies, _shapes);

            var rules = waves.ToRules();
            Waves = new WaveCycle(rules, new BitsOnlyPlanner(rules, bit.BudgetCost), Wallet, Lives);
            Waves.PhaseChanged += OnPhaseChanged;
            WaveRunner = CreateChild<WaveRunner>("Waves");
            WaveRunner.Init(Waves, Spawner, new[] { bit });

            CreateChild<DebugHud>("DebugHud").Init(Wallet, Lives, Waves, Restart);

            Events.TowerPlaced += OnTowerPlaced;
            RefreshRoute();

            var fitter = camera.GetComponent<CameraFitter>();
            if (fitter == null)
                fitter = camera.gameObject.AddComponent<CameraFitter>();
            fitter.Init(Grid);
        }

        private void OnDestroy()
        {
            if (Events != null)
                Events.TowerPlaced -= OnTowerPlaced;
            _shapes?.Dispose();
        }

        private void OnTowerPlaced(Vector2Int cell, TowerKind kind)
        {
            RefreshRoute();
            Enemies.RerouteAll(Grid);
        }

        private void OnPhaseChanged(WavePhase phase)
        {
            if (Waves.IsFinished)
                FreezeField();
        }

        // Рівень закінчено: вороги й вежі завмирають, будувати більше не можна.
        private void FreezeField()
        {
            TowerBuilder.IsLocked = true;
            foreach (var enemy in Enemies.Alive)
                enemy.enabled = false;
            foreach (var tower in TowerBuilder.Towers)
                tower.enabled = false;
        }

        private T CreateChild<T>(string childName) where T : Component
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
