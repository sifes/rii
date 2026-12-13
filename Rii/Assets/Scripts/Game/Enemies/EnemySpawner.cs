using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Visual;
using Rii.Grid;
using Rii.Navigation;
using UnityEngine;

namespace Rii.Game.Enemies
{
    /// <summary>Випускає ворогів на вході й прибирає тих, хто дійшов до Ядра.</summary>
    public sealed class EnemySpawner : MonoBehaviour
    {
        private const float EnemyScale = 0.45f;

        private GridMap _grid;
        private CoreLives _lives;
        private EnemyRegistry _registry;
        private ShapeFactory _shapes;

        public void Init(GridMap grid, CoreLives lives, EnemyRegistry registry, ShapeFactory shapes)
        {
            _grid = grid;
            _lives = lives;
            _registry = registry;
            _shapes = shapes;
        }

        public Enemy Spawn(EnemyConfig config)
        {
            var sprite = config.Sprite != null ? config.Sprite : _shapes.Circle;
            var body = SpriteObjects.Create(transform, config.name, sprite, Palette.Swarm,
                SortingOrders.Enemies, CellMath.CellCenter(_grid.Entrance), EnemyScale);

            var enemy = body.gameObject.AddComponent<Enemy>();
            enemy.Init(config, Pathfinder.FindPath(_grid, _grid.Entrance, _grid.Core));
            enemy.ReachedCore += OnReachedCore;
            _registry.Add(enemy);
            return enemy;
        }

        private void OnReachedCore(Enemy enemy)
        {
            enemy.ReachedCore -= OnReachedCore;
            _registry.Remove(enemy);
            _lives.Lose(enemy.Config.CoreDamage);
            Destroy(enemy.gameObject);
        }
    }
}
