using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Rii.Game.Effects
{
    /// <summary>
    /// Короткі спалахи світла на полі. Джерел стала кількість: коли всі зайняті,
    /// новий спалах забирає те, що засвітилося найдавніше.
    /// </summary>
    public sealed class FlashPool : MonoBehaviour
    {
        public const int Capacity = 12;

        private readonly Light2D[] _lights = new Light2D[Capacity];
        private readonly float[] _left = new float[Capacity];
        private readonly float[] _duration = new float[Capacity];
        private readonly float[] _intensity = new float[Capacity];
        private int _next;

        public int ActiveCount => _lights.Count(light => light.enabled);

        public void Show(Vector2 position, Color color, float radius, float intensity, float seconds)
        {
            var light = _lights[_next];
            light.transform.localPosition = position;
            light.color = color;
            light.pointLightOuterRadius = radius;
            light.intensity = intensity;
            light.enabled = true;

            _left[_next] = _duration[_next] = seconds;
            _intensity[_next] = intensity;
            _next = (_next + 1) % Capacity;
        }

        /// <summary>Один крок часу гри: спалахи рівномірно згасають.</summary>
        public void Tick(float deltaTime)
        {
            for (var i = 0; i < Capacity; i++)
            {
                if (!_lights[i].enabled)
                    continue;

                _left[i] -= deltaTime;
                _lights[i].intensity = _intensity[i] * Mathf.Max(0f, _left[i] / _duration[i]);
                _lights[i].enabled = _left[i] > 0f;
            }
        }

        private void Awake()
        {
            for (var i = 0; i < Capacity; i++)
            {
                var go = new GameObject("Flash");
                go.transform.SetParent(transform, false);
                var light = go.AddComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.pointLightInnerRadius = 0f;
                light.falloffIntensity = 0.6f;
                light.enabled = false;
                _lights[i] = light;
            }
        }

        private void Update() => Tick(Time.deltaTime);
    }
}
