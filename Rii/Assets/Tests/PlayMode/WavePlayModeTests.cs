using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.Config;
using Rii.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>
    /// Тест із розділу «Тестування» GDD: хвиля спавнить стільки ворогів, скільки дозволяє
    /// бюджет, а після останнього починається будівництво. Сесію зібрано з коду, без сцени рівня.
    /// </summary>
    public sealed class WavePlayModeTests
    {
        private const float RealTimeLimit = 30f;

        private readonly List<ScriptableObject> _configs = new List<ScriptableObject>();
        private GameSession _session;

        [UnitySetUp]
        public IEnumerator CreateSession()
        {
            var empty = SceneManager.CreateScene("WavePlayModeTest");
            SceneManager.SetActiveScene(empty);
            for (var i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene != empty)
                    yield return SceneManager.UnloadSceneAsync(scene);
            }

            new GameObject("Main Camera", typeof(Camera)) { tag = "MainCamera" }.transform.position = Vector3.back * 10f;

            var go = new GameObject("GameSession");
            go.SetActive(false);
            _session = go.AddComponent<GameSession>();
            _session.Configure(Config<LevelConfig>(), Config<WaveConfig>(), Config<DirectorConfig>(),
                new[] { Config<TowerConfig>() }, new[] { Config<EnemyConfig>() });
            go.SetActive(true);
        }

        [TearDown]
        public void CleanUp()
        {
            Time.timeScale = 1f;
            foreach (var config in _configs)
                Object.Destroy(config);
            _configs.Clear();
        }

        [UnityTest]
        public IEnumerator Wave1_SpawnsBudgetCount_ThenBuildPhase()
        {
            var spawned = 0;
            var phases = new List<WavePhase>();
            _session.Waves.SpawnRequested += _ => spawned++;
            _session.Waves.PhaseChanged += phase => phases.Add(phase);

            // Гра йде сама: таймер будівництва, спавн і рух ворогів.
            Time.timeScale = 10f;
            var deadline = Time.realtimeSinceStartup + RealTimeLimit;
            while (_session.Waves.Wave == 1 && Time.realtimeSinceStartup < deadline)
                yield return null;

            Assert.That(spawned, Is.EqualTo(100 / 10));
            Assert.That(_session.Waves.Wave, Is.EqualTo(2));
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(phases, Is.EqualTo(new[] { WavePhase.Attack, WavePhase.Build }));
            Assert.That(_session.Enemies.Alive, Is.Empty);
            Assert.That(_session.Lives.Current, Is.EqualTo(10));
        }

        private T Config<T>() where T : ScriptableObject
        {
            var config = ScriptableObject.CreateInstance<T>();
            _configs.Add(config);
            return config;
        }
    }
}
