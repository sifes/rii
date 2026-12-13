using System;
using System.Collections.Generic;
using System.Linq;
using Rii.Game.Config;
using Rii.Game.Enemies;
using Rii.Waves;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Waves
{
    /// <summary>
    /// Веде <see cref="WaveCycle"/> у часі гри: випускає замовлених ворогів
    /// і повідомляє, коли вони вибувають. Пробіл починає хвилю раніше.
    /// </summary>
    public sealed class WaveRunner : MonoBehaviour
    {
        private readonly HashSet<Enemy> _waveEnemies = new HashSet<Enemy>();

        private WaveCycle _waves;
        private EnemySpawner _spawner;
        private Dictionary<EnemyKind, EnemyConfig> _configs;

        public void Init(WaveCycle waves, EnemySpawner spawner, IEnumerable<EnemyConfig> configs)
        {
            _waves = waves;
            _spawner = spawner;
            _configs = configs.ToDictionary(config => config.Kind);

            _waves.SpawnRequested += OnSpawnRequested;
            _spawner.Resolved += OnEnemyResolved;
        }

        public void Tick(float deltaTime) => _waves.Tick(deltaTime);

        private void Update()
        {
            if (_waves == null)
                return;

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                _waves.StartWaveNow();

            Tick(Time.deltaTime);
        }

        private void OnSpawnRequested(EnemyKind kind)
        {
            if (!_configs.TryGetValue(kind, out var config))
                throw new InvalidOperationException($"Немає EnemyConfig для ворога {kind}");

            _waveEnemies.Add(_spawner.Spawn(config));
        }

        private void OnEnemyResolved(Enemy enemy)
        {
            if (_waveEnemies.Remove(enemy))
                _waves.NotifyEnemyResolved();
        }
    }
}
