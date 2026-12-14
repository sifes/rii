using System.Collections.Generic;
using Rii.Combat;
using Rii.Game.Enemies;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>Лаг: сповільнює одразу всіх ворогів у своїй дальності, шкоди не завдає.</summary>
    public sealed class LagTower : Tower
    {
        public const float PulseSeconds = 0.25f;

        private readonly List<Enemy> _hits = new List<Enemy>();

        private FireCooldown _cooldown;
        private TimedSprite _pulse;

        public bool IsPulseVisible => _pulse.IsVisible;

        protected override void OnInit(ShapeFactory shapes)
        {
            _cooldown = new FireCooldown(Config.ShotsPerSecond);
            _pulse = new TimedSprite(SpriteObjects.Create(transform, "Pulse", shapes.RangeDisc, Palette.Beam,
                SortingOrders.Range, Vector2.zero, Config.Range * 2f));
        }

        public override void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
            _pulse.Tick(deltaTime);

            if (!_cooldown.IsReady)
                return;

            TargetSelector.InRadius(Position, Config.Range, Enemies.Alive, _hits);
            if (_hits.Count == 0)
                return;

            _cooldown.Consume();
            _pulse.Show(PulseSeconds);
            NotifyActed(Position);
            foreach (var enemy in _hits)
                enemy.ApplySlow(Stats.Slow, Config.SlowSeconds);
            _hits.Clear();
        }

        // Коли рівень закінчено, вежу вимикають: хвиля не має застигнути на полі.
        private void OnDisable() => _pulse?.Hide();
    }
}
