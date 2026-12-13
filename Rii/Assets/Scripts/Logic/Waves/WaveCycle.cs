using System;
using System.Collections.Generic;
using Rii.Economy;

namespace Rii.Waves
{
    public enum WavePhase
    {
        Build,
        Attack,
        Victory,
        Defeat,
    }

    /// <summary>
    /// Цикл рівня (GDD: «Ігровий цикл»): будівництво → атака → наступна хвиля,
    /// перемога після останньої хвилі або поразка, коли в Ядра скінчилися життя.
    /// </summary>
    public sealed class WaveCycle
    {
        // Похибка додавання часток секунди не має затримувати подію на кадр.
        private const float Epsilon = 1e-4f;

        private readonly WaveRules _rules;
        private readonly IWavePlanner _planner;
        private readonly Wallet _wallet;

        private IReadOnlyList<SpawnOrder> _plan;
        private int _spawned;
        private int _resolved;
        private float _untilNextSpawn;

        public WaveCycle(WaveRules rules, IWavePlanner planner, Wallet wallet, CoreLives lives)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _planner = planner ?? throw new ArgumentNullException(nameof(planner));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            if (lives == null)
                throw new ArgumentNullException(nameof(lives));

            lives.Depleted += OnLivesDepleted;
            PrepareWave(1);
        }

        public event Action<WavePhase> PhaseChanged;

        /// <summary>Почалася атака хвилі з цим номером.</summary>
        public event Action<int> WaveStarted;

        /// <summary>
        /// Хвилю витримано; у GDD — OnWaveEnded. Настає до того, як складено план
        /// наступної хвилі, тож «Хід Рою» ще встигає на нього вплинути.
        /// </summary>
        public event Action<int> WaveEnded;

        /// <summary>Час випустити ворога на поле.</summary>
        public event Action<EnemyKind> SpawnRequested;

        public WavePhase Phase { get; private set; } = WavePhase.Build;

        /// <summary>Номер поточної хвилі, від 1.</summary>
        public int Wave { get; private set; }

        public int TotalWaves => _rules.TotalWaves;

        /// <summary>Скільки секунд лишилося будувати; поза фазою будівництва — 0.</summary>
        public float BuildTimeLeft { get; private set; }

        /// <summary>Скільки секунд триває або тривала атака цієї хвилі.</summary>
        public float AttackTime { get; private set; }

        /// <summary>Скільки ворогів хвилі ще не вибуло, разом із тими, що не вийшли на поле.</summary>
        public int EnemiesLeft => _plan.Count - _resolved;

        public bool IsFinished => Phase == WavePhase.Victory || Phase == WavePhase.Defeat;

        public void Tick(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || deltaTime < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, "Час не може йти назад");

            if (Phase == WavePhase.Attack)
            {
                AttackTime += deltaTime;
                SpawnDue(deltaTime);
            }
            else if (Phase == WavePhase.Build)
            {
                var overtime = deltaTime - BuildTimeLeft;
                if (overtime >= -Epsilon)
                    StartAttack(Math.Max(0f, overtime));
                else
                    BuildTimeLeft -= deltaTime;
            }
        }

        /// <summary>Починає атаку, не чекаючи таймера. Поза фазою будівництва нічого не робить.</summary>
        public void StartWaveNow()
        {
            if (Phase == WavePhase.Build)
                StartAttack(0f);
        }

        /// <summary>
        /// Одного ворога хвилі вбито або він дійшов до Ядра. Життя за нього треба зняти
        /// до виклику, інакше остання хвиля могла б зарахуватися з мертвим Ядром.
        /// </summary>
        public void NotifyEnemyResolved()
        {
            if (Phase != WavePhase.Attack)
                return;
            if (_resolved >= _spawned)
                throw new InvalidOperationException("Вибуло більше ворогів, ніж випущено у хвилі");

            _resolved++;
            EndWaveIfCleared();
        }

        private void StartAttack(float overtime)
        {
            BuildTimeLeft = 0f;
            AttackTime = overtime;
            SetPhase(WavePhase.Attack);
            WaveStarted?.Invoke(Wave);
            SpawnDue(overtime);
        }

        private void SpawnDue(float deltaTime)
        {
            _untilNextSpawn -= deltaTime;
            while (Phase == WavePhase.Attack && _spawned < _plan.Count && _untilNextSpawn <= Epsilon)
            {
                var order = _plan[_spawned++];
                _untilNextSpawn += order.DelayAfter;
                SpawnRequested?.Invoke(order.Kind);
            }
            EndWaveIfCleared();
        }

        private void EndWaveIfCleared()
        {
            if (Phase != WavePhase.Attack || _spawned < _plan.Count || _resolved < _spawned)
                return;

            _wallet.Add(_rules.WaveClearBonus);
            WaveEnded?.Invoke(Wave);

            if (Wave == _rules.TotalWaves)
            {
                SetPhase(WavePhase.Victory);
                return;
            }

            PrepareWave(Wave + 1);
            SetPhase(WavePhase.Build);
        }

        private void PrepareWave(int wave)
        {
            Wave = wave;
            BuildTimeLeft = _rules.BuildTime;
            AttackTime = 0f;
            _plan = _planner.Plan(wave);
            _spawned = 0;
            _resolved = 0;
            _untilNextSpawn = 0f;
        }

        private void OnLivesDepleted()
        {
            if (IsFinished)
                return;

            BuildTimeLeft = 0f;
            SetPhase(WavePhase.Defeat);
        }

        private void SetPhase(WavePhase phase)
        {
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
