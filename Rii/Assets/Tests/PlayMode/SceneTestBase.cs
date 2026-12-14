using System.Collections;
using System.IO;
using NUnit.Framework;
using Rii.Game;
using Rii.Session;
using Rii.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>
    /// Перед кожним тестом заново завантажує сцену зі стандартними налаштуваннями,
    /// а після нього повертає налаштування, які були на комп'ютері.
    /// </summary>
    public abstract class SceneTestBase
    {
        private const int SnapshotWidth = 1280;
        private const int SnapshotHeight = 720;

        protected Camera _camera;

        private readonly GameSettings _settings = new GameSettings(new PlayerPrefsStore());
        private float _savedMusic;
        private float _savedEffects;
        private Difficulty _savedDifficulty;

        protected GameSettings Settings => _settings;

        protected abstract string SceneName { get; }

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            UseDefaultSettings();
            // Звук грає, але динаміки мовчать: тести запускають і вночі.
            AudioListener.volume = 0f;
            BeforeLoad();
            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            yield return null;

            _camera = Camera.main;
            AfterLoad();
        }

        [TearDown]
        public void RestoreSettings()
        {
            AudioListener.volume = 1f;
            _settings.MusicVolume = _savedMusic;
            _settings.EffectsVolume = _savedEffects;
            _settings.Difficulty = _savedDifficulty;
        }

        /// <summary>Готує оточення, яке сцена має застати вже готовим.</summary>
        protected virtual void BeforeLoad()
        {
        }

        protected virtual void AfterLoad()
        {
        }

        private void UseDefaultSettings()
        {
            _savedMusic = _settings.MusicVolume;
            _savedEffects = _settings.EffectsVolume;
            _savedDifficulty = _settings.Difficulty;

            _settings.MusicVolume = GameSettings.DefaultVolume;
            _settings.EffectsVolume = GameSettings.DefaultVolume;
            _settings.Difficulty = Difficulty.Normal;
        }

        /// <summary>Зберігає кадр камери в Logs/snapshots для перегляду очима.</summary>
        protected IEnumerator SaveSnapshot(string fileName)
        {
            // Камера бере формат текстури: у 8-бітній яскравість обрізалася б до Bloom, і знімок був би без ореолів.
            var target = new RenderTexture(SnapshotWidth, SnapshotHeight, 24, RenderTextureFormat.DefaultHDR);
            _camera.targetTexture = target;
            yield return null;
            yield return null;

            _camera.Render();
            var previous = RenderTexture.active;
            var screen = RenderTexture.GetTemporary(SnapshotWidth, SnapshotHeight, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB);
            Graphics.Blit(target, screen);
            RenderTexture.active = screen;
            var image = new Texture2D(SnapshotWidth, SnapshotHeight, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, SnapshotWidth, SnapshotHeight), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(screen);
            _camera.targetTexture = null;
            // Інтерфейс повертається до розміру вікна лише в наступному кадрі.
            yield return null;

            var folder = Path.Combine(Application.dataPath, "..", "Logs", "snapshots");
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, fileName);
            File.WriteAllBytes(path, image.EncodeToPNG());

            Object.Destroy(image);
            Object.Destroy(target);
            Assert.That(File.Exists(path), Is.True);
        }
    }
}
