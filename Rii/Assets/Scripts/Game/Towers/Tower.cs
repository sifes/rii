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

        private bool _isReady;

        public TowerConfig Config { get; private set; }
        public Vector2Int Cell { get; private set; }
        protected Vector2 Position { get; private set; }
        protected EnemyRegistry Enemies { get; private set; }
        protected Wallet Wallet { get; private set; }

        public void Init(TowerConfig config, Vector2Int cell, EnemyRegistry enemies, Wallet wallet,
            ShapeFactory shapes)
        {
            Config = config;
            Cell = cell;
            Enemies = enemies;
            Wallet = wallet;
            Position = CellMath.CellCenter(cell);
            transform.localPosition = Position;

            SpriteObjects.Create(transform, "Body", shapes.ForTower(config), Palette.Player,
                SortingOrders.Towers, Vector2.zero, BodyScale);

            OnInit(shapes);
            _isReady = true;
        }

        /// <summary>Один крок часу гри. Update викликає його щокадру.</summary>
        public abstract void Tick(float deltaTime);

        /// <summary>Готує власні частини вежі; конфіг і місце вже задано.</summary>
        protected abstract void OnInit(ShapeFactory shapes);

        private void Update()
        {
            if (_isReady)
                Tick(Time.deltaTime);
        }
    }
}
