using Rii.Adaptation;
using Rii.Audio;
using Rii.Economy;
using Rii.Waves;
using UnityEngine;

namespace Rii.Game.Audio
{
    /// <summary>Озвучує рівень: слухає події гри й нічого в ній не змінює.</summary>
    public sealed class LevelSounds : MonoBehaviour
    {
        /// <summary>За скільки секунд до атаки лунає сигнал.</summary>
        public const float WarningSeconds = 3f;

        private SoundPlayer _player;
        private GameEvents _events;
        private CoreLives _lives;
        private WaveCycle _waves;
        private Director _director;
        private float _pressingPitch;
        private int _lastLives;
        private int _announcedWave;

        public void Init(SoundPlayer player, SoundBank bank, GameEvents events, CoreLives lives, WaveCycle waves,
            Director director)
        {
            _player = player;
            _pressingPitch = bank.PressingPitch;
            _events = events;
            _lives = lives;
            _waves = waves;
            _director = director;
            _lastLives = lives.Current;

            _events.TowerPlaced += OnTowerPlaced;
            _events.TowerUpgraded += OnTowerUpgraded;
            _events.TowerSold += OnTowerSold;
            _events.TowerActed += OnTowerActed;
            _events.EnemyKilled += OnEnemyKilled;
            _lives.Changed += OnLivesChanged;
            _waves.WaveStarted += Announce;
            _waves.PhaseChanged += OnPhaseChanged;
        }

        private void OnDestroy()
        {
            if (_events == null)
                return;

            _events.TowerPlaced -= OnTowerPlaced;
            _events.TowerUpgraded -= OnTowerUpgraded;
            _events.TowerSold -= OnTowerSold;
            _events.TowerActed -= OnTowerActed;
            _events.EnemyKilled -= OnEnemyKilled;
            _lives.Changed -= OnLivesChanged;
            _waves.WaveStarted -= Announce;
            _waves.PhaseChanged -= OnPhaseChanged;
        }

        private void Update()
        {
            if (_waves == null)
                return;

            if (_waves.Phase == WavePhase.Build && _waves.BuildTimeLeft <= WarningSeconds)
                Announce(_waves.Wave);
            _player.TargetPitch = !_waves.IsFinished && _director.Mood == SwarmMood.Pressing ? _pressingPitch : 1f;
        }

        // Один сигнал на хвилю: або за три секунди, або одразу, якщо її почали раніше.
        private void Announce(int wave)
        {
            if (_announcedWave == wave)
                return;

            _announcedWave = wave;
            _player.Play(SoundId.WaveSoon);
        }

        private void OnTowerPlaced(Vector2Int cell, TowerKind kind) => _player.Play(SoundId.Build);
        private void OnTowerUpgraded(Vector2Int cell, TowerKind kind) => _player.Play(SoundId.Upgrade);
        private void OnTowerSold(Vector2Int cell, TowerKind kind) => _player.Play(SoundId.Sell);
        private void OnTowerActed(TowerAction action) => _player.Play(SoundOf(action.Kind));

        private void OnEnemyKilled(EnemyDeath death) =>
            _player.Play(death.Kind == EnemyKind.Boss ? SoundId.BossDown : SoundId.EnemyDown);

        private void OnLivesChanged(int lives)
        {
            if (lives < _lastLives)
                _player.Play(SoundId.CoreHit);
            _lastLives = lives;
        }

        private void OnPhaseChanged(WavePhase phase)
        {
            if (phase == WavePhase.Victory)
                _player.Play(SoundId.Victory);
            else if (phase == WavePhase.Defeat)
                _player.Play(SoundId.Defeat);
        }

        private static SoundId SoundOf(TowerKind kind)
        {
            switch (kind)
            {
                case TowerKind.Impulse: return SoundId.Impulse;
                case TowerKind.Lag: return SoundId.Lag;
                case TowerKind.Miner: return SoundId.Miner;
                default: return SoundId.Laser;
            }
        }
    }
}
