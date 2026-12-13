using Rii.Combat;
using Rii.Game.Config;
using Rii.Game.Enemies;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Towers
{
    /// <summary>
    /// Лазер: миттєвий промінь у ворога, якому лишилося найменше йти до Ядра.
    /// Шкода настає в момент пострілу, промінь видно ще <see cref="BeamSeconds"/>.
    /// </summary>
    public sealed class LaserTower : MonoBehaviour
    {
        public const float BeamSeconds = 0.1f;

        private const float BodyScale = 0.72f;
        private const float BeamWidth = 0.08f;

        private EnemyRegistry _enemies;
        private FireCooldown _cooldown;
        private SpriteRenderer _beam;
        private Vector2 _position;
        private float _beamLeft;

        public TowerConfig Config { get; private set; }
        public bool IsBeamVisible => _beam.enabled;

        public void Init(TowerConfig config, Vector2Int cell, EnemyRegistry enemies, ShapeFactory shapes)
        {
            Config = config;
            _enemies = enemies;
            _cooldown = new FireCooldown(config.ShotsPerSecond);
            _position = CellMath.CellCenter(cell);
            transform.localPosition = _position;

            var sprite = config.Sprite != null ? config.Sprite : shapes.Square;
            SpriteObjects.Create(transform, "Body", sprite, Palette.Player, SortingOrders.Towers, Vector2.zero, BodyScale);
            _beam = SpriteObjects.Create(transform, "Beam", shapes.Square, Palette.Beam, SortingOrders.Beam, Vector2.zero, 1f);
            _beam.enabled = false;
        }

        public void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
            _beamLeft -= deltaTime;
            if (_beamLeft <= 0f)
                _beam.enabled = false;

            if (!_cooldown.IsReady)
                return;

            var target = TargetSelector.ClosestToCore(_position, Config.Range, _enemies.Alive);
            if (target == null)
                return;

            _cooldown.Consume();
            ShowBeam(target.Position);
            target.TakeDamage(Config.Damage, Config.Kind);
        }

        private void Update()
        {
            if (_cooldown != null)
                Tick(Time.deltaTime);
        }

        // Коли рівень закінчено, вежу вимикають: промінь не має застигнути на полі.
        private void OnDisable()
        {
            if (_beam != null)
                _beam.enabled = false;
        }

        private void ShowBeam(Vector2 to)
        {
            var offset = to - _position;
            var beam = _beam.transform;
            beam.localPosition = offset * 0.5f;
            beam.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg);
            beam.localScale = new Vector3(offset.magnitude, BeamWidth, 1f);

            _beam.enabled = true;
            _beamLeft = BeamSeconds;
        }
    }
}
