using System;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Visual;
using Rii.Navigation;
using UnityEngine;

namespace Rii.Game.Enemies
{
    /// <summary>
    /// Випускає ворогів на вході й прибирає їх: за вбитого дає нагороду,
    /// а той, хто дійшов до Ядра, забирає життя.
    /// </summary>
    public sealed class EnemySpawner : MonoBehaviour
    {
        private Navigator _navigator;
        private Wallet _wallet;
        private RewardBonus _bonus;
        private CoreLives _lives;
        private GameEvents _events;
        private EnemyRegistry _registry;
        private ShapeFactory _shapes;

        /// <summary>
        /// Ворог вибув: його вбито або він дійшов до Ядра. Настає останнім,
        /// коли нагороду вже нараховано, а життя вже знято.
        /// </summary>
        public event Action<Enemy> Resolved;

        public void Init(Navigator navigator, Wallet wallet, RewardBonus bonus, CoreLives lives, GameEvents events,
            EnemyRegistry registry, ShapeFactory shapes)
        {
            _navigator = navigator;
            _wallet = wallet;
            _bonus = bonus;
            _lives = lives;
            _events = events;
            _registry = registry;
            _shapes = shapes;
        }

        public Enemy Spawn(EnemyConfig config)
        {
            var go = new GameObject(config.name);
            go.transform.SetParent(transform, false);

            var enemy = go.AddComponent<Enemy>();
            enemy.Init(config, _navigator.FindPathFromEntrance(config.DangerWeight), _shapes);
            enemy.Damaged += _events.RaiseEnemyDamaged;
            enemy.Died += OnDied;
            enemy.ReachedCore += OnReachedCore;
            _registry.Add(enemy);
            return enemy;
        }

        private void OnDied(Enemy enemy)
        {
            Despawn(enemy);
            _wallet.Add(_bonus.Apply(enemy.Config.Reward));
            _events.RaiseEnemyKilled(new EnemyDeath(enemy.Config.Kind, enemy.Position));
            Resolved?.Invoke(enemy);
        }

        private void OnReachedCore(Enemy enemy)
        {
            Despawn(enemy);
            _lives.Lose(enemy.Config.CoreDamage);
            Resolved?.Invoke(enemy);
        }

        private void Despawn(Enemy enemy)
        {
            enemy.Damaged -= _events.RaiseEnemyDamaged;
            enemy.Died -= OnDied;
            enemy.ReachedCore -= OnReachedCore;
            _registry.Remove(enemy);
            Destroy(enemy.gameObject);
        }
    }
}
