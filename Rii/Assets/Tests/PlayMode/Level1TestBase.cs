using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.Enemies;
using Rii.Waves;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Перед кожним тестом заново завантажує рівень 1.</summary>
    public abstract class Level1TestBase
    {
        private const string SceneName = "Level1_Gateway";
        private const int SnapshotWidth = 1280;
        private const int SnapshotHeight = 720;

        protected GameSession _session;
        protected Camera _camera;

        /// <summary>Вежа, вибрана до початку тесту; null — як у грі, нічого не вибрано.</summary>
        protected virtual TowerKind? InitialTower => TowerKind.Laser;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            BeforeLoad();
            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            yield return null;

            _session = Object.FindFirstObjectByType<GameSession>();
            _camera = Camera.main;

            if (InitialTower is { } kind)
                SelectTower(kind);
        }

        /// <summary>Готує оточення, яке сцена має застати вже готовим.</summary>
        protected virtual void BeforeLoad()
        {
        }

        protected void SelectTower(TowerKind kind) =>
            _session.TowerBuilder.Select(_session.TowerConfigs.First(config => config.Kind == kind));

        /// <summary>Випускає ворога поза хвилею.</summary>
        protected Enemy Spawn(EnemyKind kind) => _session.Spawner.Spawn(_session.EnemyConfigOf(kind));

        protected Enemy SpawnBit() => Spawn(EnemyKind.Bit);

        /// <summary>Ворог на прямому маршруті, за x клітинок від входу.</summary>
        protected Enemy EnemyAt(EnemyKind kind, float x)
        {
            var enemy = Spawn(kind);
            enemy.Tick(x / enemy.Config.Speed);
            Assert.That(enemy.Position.x, Is.EqualTo(x).Within(1e-3f));
            return enemy;
        }

        protected Enemy BitAt(float x) => EnemyAt(EnemyKind.Bit, x);

        /// <summary>Зберігає кадр камери в Logs/snapshots для перегляду очима.</summary>
        protected IEnumerator SaveSnapshot(string fileName)
        {
            var target = new RenderTexture(SnapshotWidth, SnapshotHeight, 24);
            _camera.targetTexture = target;
            yield return null;
            yield return null;

            _camera.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(SnapshotWidth, SnapshotHeight, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, SnapshotWidth, SnapshotHeight), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            _camera.targetTexture = null;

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
