using System.Collections;
using System.IO;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.Grid;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    public sealed class Level1SceneTests
    {
        private const string SceneName = "Level1_Gateway";
        private const int SnapshotWidth = 1280;
        private const int SnapshotHeight = 720;

        private GameSession _session;
        private Camera _camera;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
            yield return null;

            _session = Object.FindFirstObjectByType<GameSession>();
            _camera = Camera.main;
        }

        [Test]
        public void Scene_HasSessionWithGrid()
        {
            Assert.That(_session, Is.Not.Null);
            Assert.That(_session.enabled, Is.True, "GameSession вимкнувся — дивись помилку в консолі");
            Assert.That(_session.Grid, Is.Not.Null);
            Assert.That(_session.GridView.CellCount, Is.EqualTo(16 * 9));
        }

        [Test]
        public void Route_IsStraightFromEntranceToCore()
        {
            var route = _session.Route;

            Assert.That(route, Is.Not.Null);
            Assert.That(route, Has.Count.EqualTo(16));
            Assert.That(route[0], Is.EqualTo(_session.Grid.Entrance));
            Assert.That(route[route.Count - 1], Is.EqualTo(_session.Grid.Core));
            // Точка в центрі кожної клітинки й посередині між сусідніми.
            Assert.That(_session.RoutePreview.VisibleDots, Is.EqualTo(16 * 2 - 1));
        }

        [Test]
        public void Route_AfterWall_GoesAroundAndHidesWhenClosed()
        {
            var grid = _session.Grid;
            for (var y = 0; y <= 7; y++)
                grid.SetBlocked(new Vector2Int(7, y), true);
            _session.RefreshRoute();

            Assert.That(_session.Route, Does.Contain(new Vector2Int(7, 8)));

            grid.SetBlocked(new Vector2Int(7, 8), true);
            _session.RefreshRoute();

            Assert.That(_session.Route, Is.Null);
            Assert.That(_session.RoutePreview.VisibleDots, Is.Zero);
        }

        [Test]
        public void Scene_HasCellHighlighter()
        {
            Assert.That(Object.FindFirstObjectByType<CellHighlighter>(), Is.Not.Null);
        }

        [UnityTest]
        public IEnumerator Camera_ShowsWholeGrid_AtCommonAspects()
        {
            foreach (var size in new[] { new Vector2Int(1280, 720), new Vector2Int(1024, 768), new Vector2Int(2560, 1080) })
            {
                var target = new RenderTexture(size.x, size.y, 24);
                _camera.targetTexture = target;
                yield return null;
                yield return null;

                var grid = _session.Grid;
                AssertInView(new Vector3(-0.5f, -0.5f), size);
                AssertInView(new Vector3(grid.Width - 0.5f, grid.Height - 0.5f), size);

                _camera.targetTexture = null;
                Object.Destroy(target);
            }
        }

        [UnityTest]
        public IEnumerator Snapshot_SavedToLogs()
        {
            yield return SaveSnapshot("level1.png");
        }

        [UnityTest]
        public IEnumerator Snapshot_WithWall_SavedToLogs()
        {
            for (var y = 0; y <= 7; y++)
                _session.Grid.SetBlocked(new Vector2Int(7, y), true);
            _session.RefreshRoute();

            yield return SaveSnapshot("level1-wall.png");
        }

        private IEnumerator SaveSnapshot(string fileName)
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

        private void AssertInView(Vector3 world, Vector2Int size)
        {
            var viewport = _camera.WorldToViewportPoint(world);
            Assert.That(viewport.x, Is.InRange(0f, 1f), $"x поза кадром для {size.x}×{size.y}");
            Assert.That(viewport.y, Is.InRange(0f, 1f), $"y поза кадром для {size.x}×{size.y}");
        }
    }
}
