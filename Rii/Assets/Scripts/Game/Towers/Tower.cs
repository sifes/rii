using System.Linq;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Enemies;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Спільна частина всіх веж: місце на полі, вигляд і хід часу.
    /// Що вежа робить, вирішує нащадок у <see cref="Tick"/>.
    /// </summary>
    public abstract class Tower : MonoBehaviour
    {
        /// <summary>Розмір силуету вежі в клітинках.</summary>
        public const float BodyScale = 0.72f;

        private const float PipSize = 0.11f;
        private const float PipStep = 0.15f;
        private const float PipBottom = -0.39f;

        private readonly SpriteRenderer[] _pips = new SpriteRenderer[TowerLevel.Max - 1];
        private GameEvents _events;
        private bool _isReady;

        public TowerConfig Config { get; private set; }

        /// <summary>Рівень вежі та вкладене в неї золото.</summary>
        public TowerLevel Level { get; private set; }

        /// <summary>Сила вежі на її нинішньому рівні.</summary>
        public TowerStats Stats { get; private set; }

        /// <summary>Скільки позначок рівня видно під силуетом.</summary>
        public int VisiblePips => _pips.Count(pip => pip.enabled);
        public Vector2Int Cell { get; private set; }
        protected Vector2 Position { get; private set; }
        protected EnemyRegistry Enemies { get; private set; }
        protected Wallet Wallet { get; private set; }

        public void Init(TowerConfig config, Vector2Int cell, EnemyRegistry enemies, Wallet wallet,
            GameEvents events, ShapeFactory shapes)
        {
            Config = config;
            Level = new TowerLevel(config.Cost, config.Upgrades);
            Cell = cell;
            Enemies = enemies;
            Wallet = wallet;
            _events = events;
            Position = CellMath.CellCenter(cell);
            transform.localPosition = Position;

            SpriteObjects.Create(transform, "Body", shapes.ForTower(config), Palette.Player,
                SortingOrders.Towers, Vector2.zero, BodyScale, shapes.Glow);

            for (var i = 0; i < _pips.Length; i++)
                _pips[i] = SpriteObjects.Create(transform, "Pip", shapes.Circle, Palette.Gold,
                    SortingOrders.Towers, Vector2.zero, PipSize);

            ShowLevel();
            OnInit(shapes);
            _isReady = true;
        }

        public void Upgrade()
        {
            Level.Upgrade();
            ShowLevel();
        }

        // Перший рівень без позначок, другий — одна, третій — дві.
        private void ShowLevel()
        {
            Stats = Config.At(Level.Current);
            var count = Level.Current - 1;
            for (var i = 0; i < _pips.Length; i++)
            {
                _pips[i].enabled = i < count;
                _pips[i].transform.localPosition = new Vector2((i - (count - 1) * 0.5f) * PipStep, PipBottom);
            }
        }

        /// <summary>Один крок часу гри. Update викликає його щокадру.</summary>
        public abstract void Tick(float deltaTime);

        /// <summary>Повідомляє, що вежа спрацювала; to — куди саме.</summary>
        protected void NotifyActed(Vector2 to) => _events.RaiseTowerActed(new TowerAction(Config.Kind, Position, to));

        /// <summary>Готує власні частини вежі; конфіг і місце вже задано.</summary>
        protected abstract void OnInit(ShapeFactory shapes);

        private void Update()
        {
            if (_isReady)
                Tick(Time.deltaTime);
        }
    }
}
