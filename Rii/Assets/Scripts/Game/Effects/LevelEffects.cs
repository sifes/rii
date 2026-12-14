using System;
using Rii.Game.Config;
using Rii.Game.Visual;
using Rii.Waves;
using UnityEngine;

namespace Rii.Game.Effects
{
    /// <summary>Світло пострілів і загибель ворогів: слухає події гри й нічого в ній не змінює.</summary>
    public sealed class LevelEffects : MonoBehaviour
    {
        private const int Particles = 12;
        private const int BossParticles = 80;

        private GameEvents _events;
        private Func<EnemyKind, EnemyConfig> _configOf;
        private ShapeFactory _shapes;

        public FlashPool Flashes { get; private set; }
        public DeathBursts Bursts { get; private set; }

        public void Init(GameEvents events, Func<EnemyKind, EnemyConfig> configOf, ShapeFactory shapes)
        {
            _events = events;
            _configOf = configOf;
            _shapes = shapes;
            Flashes = gameObject.AddComponent<FlashPool>();
            Bursts = gameObject.AddComponent<DeathBursts>();
            Bursts.Init(shapes);

            _events.TowerActed += OnTowerActed;
            _events.EnemyKilled += OnEnemyKilled;
        }

        private void OnDestroy()
        {
            if (_events == null)
                return;

            _events.TowerActed -= OnTowerActed;
            _events.EnemyKilled -= OnEnemyKilled;
        }

        private void OnTowerActed(TowerAction action)
        {
            switch (action.Kind)
            {
                case TowerKind.Laser:
                    Flashes.Show(action.To, Palette.Player, 1.2f, 1f, 0.12f);
                    break;
                case TowerKind.Impulse:
                    Flashes.Show(action.To, Palette.Player, 2.2f, 1.5f, 0.3f);
                    break;
                case TowerKind.Lag:
                    Flashes.Show(action.From, Palette.Player, 2.4f, 0.7f, 0.35f);
                    break;
                case TowerKind.Miner:
                    Flashes.Show(action.From, Palette.Gold, 1.2f, 1f, 0.4f);
                    break;
            }
        }

        private void OnEnemyKilled(EnemyDeath death)
        {
            var config = _configOf(death.Kind);
            var isBoss = death.Kind == EnemyKind.Boss;
            Bursts.Show(death.Position, _shapes.ForEnemy(config), config.VisualSize, isBoss ? BossParticles : Particles);
            if (isBoss)
                Flashes.Show(death.Position, Palette.Swarm, 4f, 3f, 0.8f);
        }
    }
}
