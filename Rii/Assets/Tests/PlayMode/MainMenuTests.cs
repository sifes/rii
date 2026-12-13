using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.UI;
using Rii.Session;
using Rii.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Головне меню справжньою мишею (GDD: «Керування та інтерфейс»).</summary>
    public sealed class MainMenuTests : SceneTestBase
    {
        private readonly TestInput _input = new TestInput();
        private MainMenu _menu;

        protected override string SceneName => "MainMenu";

        protected override void BeforeLoad() => _input.SetUp();

        protected override void AfterLoad() => _menu = Object.FindFirstObjectByType<MainMenu>();

        [TearDown]
        public void RemoveDevices() => _input.TearDown();

        [Test]
        public void IsFirstSceneOfTheGame()
        {
            Assert.That(SceneManager.GetActiveScene().buildIndex, Is.Zero);
            Assert.That(_menu.Page, Is.EqualTo(MenuPage.Home));
        }

        [UnityTest]
        public IEnumerator Play_OpensLevelSelect()
        {
            yield return _input.Click(_menu.PlayButton);

            Assert.That(_menu.Page, Is.EqualTo(MenuPage.Levels));
            Assert.That(_menu.PlayButton.gameObject.activeInHierarchy, Is.False);
            Assert.That(_menu.LevelSelect.gameObject.activeInHierarchy, Is.True);

            yield return _input.Click(_menu.LevelSelect.BackButton);
            Assert.That(_menu.Page, Is.EqualTo(MenuPage.Home));
        }

        [UnityTest]
        public IEnumerator Level1_LoadsScene()
        {
            yield return _input.Click(_menu.PlayButton);
            yield return StartLevel();

            Assert.That(SceneManager.GetActiveScene().name, Is.EqualTo("Level1_Gateway"));
            Assert.That(Object.FindFirstObjectByType<GameSession>().Difficulty, Is.EqualTo(Difficulty.Normal));
        }

        [UnityTest]
        public IEnumerator Levels2And3_AreLocked()
        {
            yield return _input.Click(_menu.PlayButton);

            var cards = _menu.LevelSelect.Cards;
            Assert.That(cards.Select(card => card.IsLocked), Is.EqualTo(new[] { false, true, true }));
            Assert.That(cards.Select(card => card.Note), Is.EqualTo(new[] { "15 хвиль", "Скоро", "Скоро" }));

            yield return _input.Click(cards[1]);
            yield return _input.Click(cards[2]);
            Assert.That(cards.Select(card => card.IsSelected), Is.EqualTo(new[] { true, false, false }));
        }

        [UnityTest]
        public IEnumerator Hard_Wave1Has11Bits()
        {
            yield return _input.Click(_menu.PlayButton);
            yield return _input.Click(_menu.LevelSelect.Difficulty.Segments[2]);
            Assert.That(Settings.Difficulty, Is.EqualTo(Difficulty.Hard));

            yield return StartLevel();
            var session = Object.FindFirstObjectByType<GameSession>();
            Assert.That(session.Difficulty, Is.EqualTo(Difficulty.Hard));

            session.Waves.StartWaveNow();
            Assert.That(session.Waves.EnemiesLeft, Is.EqualTo(11));
        }

        [UnityTest]
        public IEnumerator Settings_BackReturnsToMenu()
        {
            yield return _input.Click(_menu.SettingsButton);
            Assert.That(_menu.Page, Is.EqualTo(MenuPage.Settings));

            yield return _input.Click(_menu.Settings.BackButton);
            Assert.That(_menu.Page, Is.EqualTo(MenuPage.Home));
        }

        [UnityTest]
        public IEnumerator Authors_BackReturnsToMenu()
        {
            yield return _input.Click(_menu.AuthorsButton);
            Assert.That(_menu.Page, Is.EqualTo(MenuPage.Authors));

            yield return _input.Click(_menu.Authors.BackButton);
            Assert.That(_menu.Page, Is.EqualTo(MenuPage.Home));
        }

        [UnityTest]
        public IEnumerator VolumeSliders_SaveAtOnce_AndDoNotMixUp()
        {
            yield return _input.Click(_menu.SettingsButton);
            Assert.That(_menu.Settings.Music.Text, Is.EqualTo("70%"));

            yield return _input.Click(_menu.Settings.Music.Track, 0.25f);
            yield return _input.Click(_menu.Settings.Effects.Track, 0.9f);

            var reopened = new GameSettings(new PlayerPrefsStore());
            Assert.That(reopened.MusicVolume, Is.EqualTo(0.25f).Within(0.011f));
            Assert.That(reopened.EffectsVolume, Is.EqualTo(0.9f).Within(0.011f));
            Assert.That(_menu.Settings.Effects.Text, Is.EqualTo($"{reopened.EffectsVolume * 100f:0}%"));
        }

        [UnityTest]
        public IEnumerator SavedSettings_AreShownAfterReload()
        {
            Settings.MusicVolume = 0.4f;
            Settings.Difficulty = Difficulty.Easy;
            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            yield return null;

            var menu = Object.FindFirstObjectByType<MainMenu>();
            Assert.That(menu.Settings.Music.Text, Is.EqualTo("40%"));
            Assert.That(menu.LevelSelect.Difficulty.Selected, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Snapshots_SavedToLogs()
        {
            yield return SaveSnapshot("menu-home.png");
            yield return _input.PointAt(TestInput.ScreenPointOf(_menu.AuthorsButton));
            yield return new WaitForSeconds(0.3f);
            yield return SaveSnapshot("menu-hover.png");
            yield return _input.Click(_menu.PlayButton);
            yield return SaveSnapshot("menu-levels.png");
            yield return _input.Click(_menu.LevelSelect.BackButton);
            yield return _input.Click(_menu.SettingsButton);
            yield return SaveSnapshot("menu-settings.png");
            yield return _input.Click(_menu.Settings.BackButton);
            yield return _input.Click(_menu.AuthorsButton);
            yield return SaveSnapshot("menu-authors.png");
        }

        // Клік завантажує сцену лише в наступному кадрі.
        private IEnumerator StartLevel()
        {
            yield return _input.Click(_menu.LevelSelect.PlayButton);
            yield return null;
        }
    }
}
