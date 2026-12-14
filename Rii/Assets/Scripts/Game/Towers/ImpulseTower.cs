using System.Collections.Generic;
using Rii.Combat;
using Rii.Game.Enemies;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Імпульс: миттєвий вибух навколо ворога, якому лишилося найменше йти до Ядра.
    /// Шкоду дістають усі в радіусі вибуху, навіть ті, хто поза дальністю вежі.
    /// </summary>
    public sealed class ImpulseTower : Tower
    {
        public const float BlastSeconds = 0.25f;

        // Вбитий ворог одразу зникає з реєстру, тому цілі збираємо до нанесення шкоди.
        private readonly List<Enemy> _hits = new List<Enemy>();

        private FireCooldown _cooldown;
        private TimedSprite _blast;

        public bool IsBlastVisible => _blast.IsVisible;

        protected override void OnInit(ShapeFactory shapes)
        {
            _cooldown = new FireCooldown(Config.ShotsPerSecond);
            _blast = new TimedSprite(SpriteObjects.Create(transform, "Blast", shapes.BlastDisc, Palette.Beam,
                SortingOrders.Beam, Vector2.zero, Config.BlastRadius * 2f));
        }

        public override void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
            _blast.Tick(deltaTime);

            if (!_cooldown.IsReady)
                return;

            var target = TargetSelector.ClosestToCore(Position, Config.Range, Enemies.Alive);
            if (target == null)
                return;

            _cooldown.Consume();
            var center = target.Position;
            _blast.Transform.localPosition = center - Position;
            _blast.Show(BlastSeconds);
            NotifyActed(center);

            TargetSelector.InRadius(center, Config.BlastRadius, Enemies.Alive, _hits);
            foreach (var enemy in _hits)
                enemy.TakeDamage(Stats.Damage, Config.Kind);
            _hits.Clear();
        }

        // Коли рівень закінчено, вежу вимикають: вибух не має застигнути на полі.
        private void OnDisable() => _blast?.Hide();
    }
}
