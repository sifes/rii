using System;
using Rii.Economy;
using Rii.Waves;

namespace Rii.Adaptation
{
    /// <summary>Стежить за атакою й складає її підсумок для Директора. Кожна хвиля рахується з нуля.</summary>
    public sealed class WaveObserver
    {
        private readonly CoreLives _lives;
        private readonly WaveCycle _waves;
        private readonly Func<float> _towerDps;

        private DamageTally _damage = new DamageTally();
        private float _waveHealth;
        private int _livesAtStart;

        /// <param name="healthOf">HP одного ворога цього типу.</param>
        /// <param name="towerDps">Сумарна шкода за секунду веж, що зараз стоять на полі.</param>
        public WaveObserver(GameEvents events, CoreLives lives, WaveCycle waves,
            Func<EnemyKind, float> healthOf, Func<float> towerDps)
        {
            if (events == null)
                throw new ArgumentNullException(nameof(events));
            if (healthOf == null)
                throw new ArgumentNullException(nameof(healthOf));
            _lives = lives ?? throw new ArgumentNullException(nameof(lives));
            _waves = waves ?? throw new ArgumentNullException(nameof(waves));
            _towerDps = towerDps ?? throw new ArgumentNullException(nameof(towerDps));

            _livesAtStart = lives.Current;
            waves.WaveStarted += _ => Reset();
            waves.SpawnRequested += kind => _waveHealth += healthOf(kind);
            events.EnemyDamaged += damage => _damage.Add(damage.Source, damage.Amount);
        }

        /// <summary>Підсумок поточної хвилі. Викликати, коли вона закінчилася.</summary>
        public WaveReport Report()
        {
            var leader = _damage.Leader;
            return new WaveReport
            {
                Wave = _waves.Wave,
                LivesLost = _livesAtStart - _lives.Current,
                LivesLeft = _lives.Current,
                MaxLives = _lives.Max,
                TowerDps = _towerDps(),
                Duration = _waves.AttackTime,
                WaveHealth = _waveHealth,
                MainTower = leader,
                MainTowerShare = leader is { } kind ? _damage.By(kind) / _damage.Total : 0f,
            };
        }

        private void Reset()
        {
            _damage = new DamageTally();
            _waveHealth = 0f;
            _livesAtStart = _lives.Current;
        }
    }
}
