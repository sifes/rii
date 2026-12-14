using Rii.Combat;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Лазер: миттєвий промінь у ворога, якому лишилося найменше йти до Ядра.
    /// Шкода настає в момент пострілу, промінь видно ще <see cref="BeamSeconds"/>.
    /// </summary>
    public sealed class LaserTower : Tower
    {
        public const float BeamSeconds = 0.1f;

        private const float BeamWidth = 0.08f;

        private FireCooldown _cooldown;
        private TimedSprite _beam;

        public bool IsBeamVisible => _beam.IsVisible;

        protected override void OnInit(ShapeFactory shapes)
        {
            _cooldown = new FireCooldown(Config.ShotsPerSecond);
            _beam = new TimedSprite(SpriteObjects.Create(transform, "Beam", shapes.Square, Palette.Beam,
                SortingOrders.Beam, Vector2.zero, 1f, shapes.Glow));
        }

        public override void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
            _beam.Tick(deltaTime);

            if (!_cooldown.IsReady)
                return;

            var target = TargetSelector.ClosestToCore(Position, Config.Range, Enemies.Alive);
            if (target == null)
                return;

            _cooldown.Consume();
            ShowBeam(target.Position);
            NotifyActed(target.Position);
            target.TakeDamage(Stats.Damage, Config.Kind);
        }

        // Коли рівень закінчено, вежу вимикають: промінь не має застигнути на полі.
        private void OnDisable() => _beam?.Hide();

        private void ShowBeam(Vector2 to)
        {
            var offset = to - Position;
            var beam = _beam.Transform;
            beam.localPosition = offset * 0.5f;
            beam.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg);
            beam.localScale = new Vector3(offset.magnitude, BeamWidth, 1f);
            _beam.Show(BeamSeconds);
        }
    }
}
