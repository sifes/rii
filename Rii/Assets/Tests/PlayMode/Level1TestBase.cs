using System.Linq;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.Enemies;
using Rii.Waves;
using UnityEngine;

namespace Rii.Tests.PlayMode
{
    /// <summary>Перед кожним тестом заново завантажує рівень 1.</summary>
    public abstract class Level1TestBase : SceneTestBase
    {
        private const float LethalDamage = 100000f;

        protected GameSession _session;

        protected override string SceneName => "Level1_Gateway";

        /// <summary>Вежа, вибрана до початку тесту; null — як у грі, нічого не вибрано.</summary>
        protected virtual TowerKind? InitialTower => TowerKind.Laser;

        protected override void AfterLoad()
        {
            _session = Object.FindFirstObjectByType<GameSession>();
            if (InitialTower is { } kind)
                SelectTower(kind);
        }

        protected void SelectTower(TowerKind kind) =>
            _session.TowerBuilder.Select(_session.TowerConfigs.First(config => config.Kind == kind));

        /// <summary>Випускає ворога поза хвилею.</summary>
        protected Enemy Spawn(EnemyKind kind) => _session.Spawner.Spawn(_session.EnemyConfigOf(kind));

        protected Enemy SpawnBit() => Spawn(EnemyKind.Bit);

        /// <summary>Ворог на прямому маршруті, за x клітинок від входу.</summary>
        protected Enemy EnemyAt(EnemyKind kind, float x)
        {
            var enemy = Spawn(kind);
            enemy.Tick(x / enemy.Config.Speed);
            Assert.That(enemy.Position.x, Is.EqualTo(x).Within(1e-3f));
            return enemy;
        }

        protected Enemy BitAt(float x) => EnemyAt(EnemyKind.Bit, x);

        /// <summary>Проводить хвилю, вбиваючи кожного ворога одразу після виходу.</summary>
        protected void PassWave(TowerKind killer = TowerKind.Impulse)
        {
            _session.Waves.StartWaveNow();
            while (_session.Waves.Phase == WavePhase.Attack)
            {
                _session.Waves.Tick(0.5f);
                foreach (var enemy in _session.Enemies.Alive.ToArray())
                    enemy.TakeDamage(LethalDamage, killer);
            }
        }
    }
}
