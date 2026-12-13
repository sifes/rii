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
    /// <summary>Пауза й кінець рівня: сценарії T7 і T8 з GDD.</summary>
    public sealed class PauseAndResultTests : InputSceneTestBase
    {
        private static readonly Vector2Int Cell = new Vector2Int(5, 2);

        private PauseMenu Pause => _session.Hud.Pause;
        private ResultScreen Result => _session.Hud.Result;

        [UnityTest]
        public IEnumerator Pause_StopsEnemiesAndTimer()
        {
            yield return Click(_session.Hud.PauseButton);
            Assert.That(Pause.IsVisible, Is.True);
            Assert.That(Time.timeScale, Is.Zero);

            var timeLeft = _session.Waves.BuildTimeLeft;
            var bit = BitAt(3f);
            yield return null;
            yield return null;
            Assert.That(_session.Waves.BuildTimeLeft, Is.EqualTo(timeLeft));
            Assert.That(bit.Position.x, Is.EqualTo(3f).Within(1e-3f));

            yield return Click(Pause.ResumeButton);
            Assert.That(Pause.IsVisible, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            yield return null;
            Assert.That(_session.Waves.BuildTimeLeft, Is.LessThan(timeLeft));
            Assert.That(bit.Position.x, Is.GreaterThan(3f));
        }

        [UnityTest]
        public IEnumerator Paused_ClicksAndKeysIgnored()
        {
            yield return Press(_keyboard.digit1Key);
            yield return Click(_session.Hud.PauseButton);

            yield return ClickCell(Cell);
            yield return Press(_keyboard.spaceKey);
            yield return Press(_keyboard.fKey);
            yield return Press(_keyboard.digit2Key);
            yield return Press(_mouse.rightButton);

            Assert.That(_session.TowerBuilder.Towers, Is.Empty);
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(_session.Speed.IsFast, Is.False);
            Assert.That(_session.TowerBuilder.Selected.Kind, Is.EqualTo(TowerKind.Laser));
        }

        [UnityTest]
        public IEnumerator EscWithSelection_DeselectsFirst()
        {
            yield return Press(_keyboard.digit1Key);

            yield return Press(_keyboard.escapeKey);
            Assert.That(_session.TowerBuilder.Selected == null, Is.True);
            Assert.That(_session.Speed.IsPaused, Is.False);

            yield return Press(_keyboard.escapeKey);
            Assert.That(Pause.IsVisible, Is.True);

            yield return Press(_keyboard.escapeKey);
            Assert.That(Pause.IsVisible, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator PauseSettings_EscAndBack_ReturnToPause()
        {
            yield return Press(_keyboard.escapeKey);
            yield return Click(Pause.SettingsButton);
            Assert.That(Pause.IsSettingsOpen, Is.True);

            yield return Press(_keyboard.escapeKey);
            Assert.That(Pause.IsSettingsOpen, Is.False);
            Assert.That(Pause.IsVisible, Is.True);

            yield return Click(Pause.SettingsButton);
            yield return Click(Pause.Settings.Music.Track);
            Assert.That(Settings.MusicVolume, Is.EqualTo(0.5f).Within(0.011f));
            yield return Click(Pause.Settings.BackButton);
            Assert.That(Pause.IsSettingsOpen, Is.False);
            Assert.That(_session.Speed.IsPaused, Is.True);
        }

        [UnityTest]
        public IEnumerator Resume_KeepsFast()
        {
            yield return Press(_keyboard.fKey);
            yield return Press(_keyboard.escapeKey);
            Assert.That(Time.timeScale, Is.Zero);

            yield return Press(_keyboard.escapeKey);
            Assert.That(Time.timeScale, Is.EqualTo(2f));
        }

        [UnityTest]
        public IEnumerator ExitToMenu_FromPauseAndFast_TimeScaleIsOne()
        {
            yield return Press(_keyboard.fKey);
            yield return Press(_keyboard.escapeKey);
            yield return Click(Pause.MenuButton);
            yield return null;

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(MainMenu.SceneName));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator RestartFromPause_StartsFresh()
        {
            _session.Wallet.Add(500);
            yield return Press(_keyboard.escapeKey);
            yield return Click(Pause.RestartButton);
            yield return null;

            var fresh = Object.FindFirstObjectByType<GameSession>();
            Assert.That(fresh, Is.Not.SameAs(_session));
            Assert.That(fresh.Wallet.Gold, Is.EqualTo(300));
            Assert.That(fresh.Speed.IsPaused, Is.False);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator Defeat_ShowsStats()
        {
            SelectTower(TowerKind.Laser);
            _session.TowerBuilder.TryPlace(Cell);
            PassWave();
            _session.Waves.StartWaveNow();
            _session.Enemies.Alive.First().TakeDamage(10f, TowerKind.Laser);
            _session.Lives.Lose(20);

            Assert.That(Result.IsVisible, Is.True);
            Assert.That(Result.Title, Is.EqualTo("Поразка"));
            Assert.That(Result.Stars, Is.Zero);
            Assert.That(Result.KillsText, Is.EqualTo("10"));
            // 10 Бітів по 4 золота й бонус 25 за хвилю.
            Assert.That(Result.EarnedText, Is.EqualTo(_session.Wallet.TotalEarned.ToString()));
            Assert.That(Result.SpentText, Is.EqualTo("100"));
            // 10 Бітів по 30 HP: надлишок шкоди не рахується.
            Assert.That(Result.BestTowerText, Is.EqualTo("Імпульс, 300 шкоди"));

            yield return Press(_keyboard.escapeKey);
            yield return Press(_keyboard.spaceKey);
            Assert.That(Pause.IsVisible, Is.False, "Після кінця рівня паузи немає");

            yield return Click(Result.MenuButton);
            yield return null;
            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo(MainMenu.SceneName));
        }

        [Test]
        public void DefeatWithoutDamage_BestTowerIsDash()
        {
            _session.Lives.Lose(20);

            Assert.That(Result.BestTowerText, Is.EqualTo("—"));
            Assert.That(Result.KillsText, Is.EqualTo("0"));
        }

        [TestCase(0, 3)]
        [TestCase(3, 2)]
        [TestCase(11, 1)]
        public void Victory_ShowsStars(int lost, int stars)
        {
            _session.Lives.Lose(lost);
            while (!_session.Waves.IsFinished)
                PassWave();

            Assert.That(Result.Title, Is.EqualTo("Перемога"));
            Assert.That(Result.Stars, Is.EqualTo(stars));
            // Усіх убито «Імпульсом», тож із 4-ї хвилі контрпік заміняє частину Бітів Стрибунами.
            Assert.That(Result.KillsText, Is.EqualTo("580"));
            Assert.That(Result.EarnedText, Is.EqualTo("3 100"));
        }

        [UnityTest]
        public IEnumerator Snapshots_SavedToLogs()
        {
            yield return Press(_keyboard.escapeKey);
            yield return SaveSnapshot("pause-menu.png");
            yield return Click(Pause.SettingsButton);
            yield return SaveSnapshot("pause-settings.png");
            yield return Press(_keyboard.escapeKey);
            yield return Press(_keyboard.escapeKey);

            SelectTower(TowerKind.Laser);
            _session.TowerBuilder.TryPlace(Cell);
            _session.Lives.Lose(3);
            while (!_session.Waves.IsFinished)
                PassWave();
            yield return SaveSnapshot("result-victory.png");
        }
    }
}
