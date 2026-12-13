using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.UI;
using Rii.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>
    /// Уся гра підряд: меню, 15 хвиль, перемога, знову меню. Час іде сам, лише швидше,
    /// а ворогів знищує тест.
    /// </summary>
    public sealed class FullLevelTests : SceneTestBase
    {
        private const float GameSpeedUp = 20f;
        private const float RealTimeLimit = 120f;

        private readonly TestInput _input = new TestInput();

        protected override string SceneName => MainMenu.SceneName;

        protected override void BeforeLoad() => _input.SetUp();

        [TearDown]
        public void RemoveDevices()
        {
            Time.timeScale = 1f;
            _input.TearDown();
        }

        [UnityTest]
        public IEnumerator Level1_AllWavesFinish()
        {
            var menu = Object.FindFirstObjectByType<MainMenu>();
            yield return _input.Click(menu.PlayButton);
            yield return _input.Click(menu.LevelSelect.PlayButton);
            yield return null;

            var session = Object.FindFirstObjectByType<GameSession>();
            var bosses = 0;
            session.Waves.SpawnRequested += kind => bosses += kind == EnemyKind.Boss ? 1 : 0;

            Time.timeScale = GameSpeedUp;
            var deadline = Time.realtimeSinceStartup + RealTimeLimit;
            while (!session.Waves.IsFinished && Time.realtimeSinceStartup < deadline)
            {
                session.Waves.StartWaveNow();
                foreach (var enemy in session.Enemies.Alive.ToArray())
                    enemy.TakeDamage(100000f, TowerKind.Laser);
                yield return null;
            }

            Assert.That(session.Waves.Phase, Is.EqualTo(WavePhase.Victory));
            Assert.That(session.Waves.Wave, Is.EqualTo(15));
            Assert.That(bosses, Is.EqualTo(1));
            Assert.That(session.Hud.Result.Stars, Is.EqualTo(3));

            yield return _input.Click(session.Hud.Result.MenuButton);
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(MainMenu.SceneName));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }
    }
}
