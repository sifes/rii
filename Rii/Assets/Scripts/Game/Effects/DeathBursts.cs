using System.Linq;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.Effects
{
    /// <summary>
    /// Загибель ворога: силует розширюється й тане, навколо розлітаються уламки.
    /// Працює на власних об'єктах, бо сам ворог зникає в тому ж кадрі.
    /// </summary>
    public sealed class DeathBursts : MonoBehaviour
    {
        public const int Capacity = 24;
        public const int MaxParticles = 300;
        public const float Seconds = 0.25f;

        private const float Growth = 0.7f;

        private readonly SpriteRenderer[] _ghosts = new SpriteRenderer[Capacity];
        private readonly float[] _left = new float[Capacity];
        private readonly float[] _size = new float[Capacity];
        private ParticleSystem _particles;
        private int _next;

        public int ActiveCount => _ghosts.Count(ghost => ghost.enabled);
        public int ParticleCount => _particles.particleCount;

        public void Init(ShapeFactory shapes)
        {
            for (var i = 0; i < Capacity; i++)
            {
                _ghosts[i] = SpriteObjects.Create(transform, "Ghost", shapes.Circle, Palette.Swarm,
                    SortingOrders.Effects, Vector2.zero, 1f, shapes.Glow);
                _ghosts[i].enabled = false;
            }
            _particles = CreateParticles(shapes.Glow);
        }

        public void Show(Vector2 position, Sprite sprite, float size, int particles)
        {
            var ghost = _ghosts[_next];
            ghost.sprite = sprite;
            ghost.transform.localPosition = position;
            ghost.enabled = true;
            _left[_next] = Seconds;
            _size[_next] = size;
            Draw(_next);
            _next = (_next + 1) % Capacity;

            _particles.Emit(new ParticleSystem.EmitParams { position = position, applyShapeToPosition = true }, particles);
        }

        /// <summary>Один крок часу гри для силуетів; уламки рухає сама система частинок.</summary>
        public void Tick(float deltaTime)
        {
            for (var i = 0; i < Capacity; i++)
            {
                if (!_ghosts[i].enabled)
                    continue;

                _left[i] -= deltaTime;
                _ghosts[i].enabled = _left[i] > 0f;
                Draw(i);
            }
        }

        private void Draw(int index)
        {
            var left = Mathf.Clamp01(_left[index] / Seconds);
            var scale = _size[index] * (1f + Growth * (1f - left));
            _ghosts[index].transform.localScale = new Vector3(scale, scale, 1f);
            var color = Palette.SwarmSlowed;
            color.a = left;
            _ghosts[index].color = color;
        }

        private ParticleSystem CreateParticles(Material material)
        {
            var go = new GameObject("Particles");
            go.transform.SetParent(transform, false);
            var system = go.AddComponent<ParticleSystem>();

            var main = system.main;
            main.maxParticles = MaxParticles;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startColor = Palette.Swarm;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 3.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);

            // Частинки випускає лише Show, сама система мовчить.
            var emission = system.emission;
            emission.enabled = false;

            var shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;

            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = SortingOrders.Effects;
            return system;
        }

        private void Update()
        {
            if (_particles != null)
                Tick(Time.deltaTime);
        }
    }
}
