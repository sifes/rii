using System;
using System.Collections.Generic;
using Rii.Combat;
using Rii.Game.Config;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Enemies
{
    /// <summary>Ворог на полі: іде маршрутом, отримує шкоду, гине або доходить до Ядра.</summary>
    public sealed class Enemy : MonoBehaviour, ITargetable
    {
        private readonly SlowEffect _slow = new SlowEffect();

        private RouteFollower _follower;
        private Health _health;
        private SpriteRenderer _body;

        /// <summary>Спрацьовує один раз, коли ворог дійшов до кінця маршруту.</summary>
        public event Action<Enemy> ReachedCore;

        /// <summary>Завдано ненульової шкоди. Для смертельного удару настає перед <see cref="Died"/>.</summary>
        public event Action<EnemyDamage> Damaged;

        /// <summary>Спрацьовує один раз, коли HP скінчилися.</summary>
        public event Action<Enemy> Died;

        public EnemyConfig Config { get; private set; }
        public HpBar HpBar { get; private set; }

        public Vector2 Position => _follower.Position;
        public Vector2Int CurrentCell => _follower.CurrentCell;
        public Vector2Int NextCell => _follower.NextCell;
        public float RemainingPathLength => _follower.RemainingPathLength;

        /// <summary>false, якщо ворога вбито або він уже дійшов до Ядра.</summary>
        public bool IsAlive => !_health.IsDead && !_follower.ReachedEnd;

        public bool IsSlowed => _slow.IsActive;

        public void Init(EnemyConfig config, IReadOnlyList<Vector2Int> path, ShapeFactory shapes)
        {
            Config = config;
            _follower = new RouteFollower(path);
            _health = new Health(config.Health);
            transform.localPosition = _follower.Position;

            var sprite = config.Sprite != null ? config.Sprite : shapes.ForEnemy(config.Kind);
            _body = SpriteObjects.Create(transform, "Body", sprite, Palette.Swarm, SortingOrders.Enemies, Vector2.zero, config.VisualSize);

            var bar = new GameObject("HpBar");
            bar.transform.SetParent(transform, false);
            HpBar = bar.AddComponent<HpBar>();
            HpBar.Init(shapes, config.VisualSize);
        }

        /// <param name="pathFromNextCell">Новий шлях, що починається з <see cref="NextCell"/>.</param>
        public void Reroute(IReadOnlyList<Vector2Int> pathFromNextCell) => _follower.Reroute(pathFromNextCell);

        public void TakeDamage(float amount, TowerKind source)
        {
            if (!IsAlive)
                return;

            var applied = _health.TakeDamage(amount * Config.DamageTaken(source));
            if (applied <= 0f)
                return;

            HpBar.SetFraction(_health.Current / _health.Max);
            Damaged?.Invoke(new EnemyDamage(CellMath.CellAt(Position), source, applied));
            if (_health.IsDead)
                Died?.Invoke(this);
        }

        /// <summary>Сповільнює на час з урахуванням стійкості; повторне сповільнення лише поновлює таймер.</summary>
        /// <param name="slow">Частка швидкості, яку ворог втрачає.</param>
        public void ApplySlow(float slow, float seconds)
        {
            _slow.Apply(slow * (1f - Config.LagResistance), seconds);
            UpdateColor();
        }

        public void Tick(float deltaTime)
        {
            // Вбитий ворог існує до кінця кадру, але вже не може дійти до Ядра.
            if (!IsAlive)
                return;

            _follower.Advance(Config.Speed * _slow.Advance(deltaTime));
            UpdateColor();
            transform.localPosition = _follower.Position;

            if (_follower.ReachedEnd)
                ReachedCore?.Invoke(this);
        }

        private void UpdateColor() => _body.color = IsSlowed ? Palette.SwarmSlowed : Palette.Swarm;

        private void Update()
        {
            if (_follower != null)
                Tick(Time.deltaTime);
        }
    }
}
