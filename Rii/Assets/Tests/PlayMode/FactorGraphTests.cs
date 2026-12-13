using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Game.UI;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Графік сили Рою на екрані результату показує справжні k зіграних хвиль.</summary>
    public sealed class FactorGraphTests : Level1TestBase
    {
        private ResultScreen Result => _session.Hud.Result;
        private FactorGraph Graph => Result.Graph;

        [Test]
        public void Victory_Shows15Points()
        {
            BuildLasers();
            while (!_session.Waves.IsFinished)
                PassWave();

            Assert.That(Graph.Points, Has.Count.EqualTo(15));
            AssertPointsFollowFactor();
            Assert.That(Heights().Max(), Is.GreaterThan(Heights()[0]), "Рій мав посилитися");
        }

        [Test]
        public void DefeatOnWave4_Shows4Points()
        {
            for (var i = 0; i < 3; i++)
                PassWave();
            Lose();

            Assert.That(Graph.Points, Has.Count.EqualTo(4));
            Assert.That(Heights().Distinct().Count(), Is.EqualTo(1), "До 5-ї хвилі k не змінюється");
        }

        [Test]
        public void DefeatOnWave1_OnePoint()
        {
            Lose();

            Assert.That(Graph.Points, Has.Count.EqualTo(1));
        }

        [Test]
        public void DefeatAfterLosses_LineGoesDown()
        {
            Struggle(untilWave: 7);
            Lose();

            Assert.That(Graph.Points, Has.Count.EqualTo(7));
            AssertPointsFollowFactor();
            Assert.That(Heights().Last(), Is.LessThan(Heights()[0]));
        }

        [Test]
        public void Levels_MatchDifficulty()
        {
            Lose();

            Assert.That(Graph.Levels, Is.EqualTo(new[] { "1,2", "1", "0,85" }));
        }

        [UnityTest]
        public IEnumerator Graph_FitsWindow_AboveButtons()
        {
            while (!_session.Waves.IsFinished)
                PassWave();
            yield return null;
            yield return null;

            var graph = Corners(Graph.transform);
            foreach (RectTransform child in Graph.transform)
            {
                var corners = Corners(child);
                Assert.That(corners.Min(c => c.x), Is.GreaterThanOrEqualTo(graph[0].x - 1e-3f), child.name);
                Assert.That(corners.Max(c => c.x), Is.LessThanOrEqualTo(graph[2].x + 1e-3f), child.name);
                Assert.That(corners.Min(c => c.y), Is.GreaterThanOrEqualTo(graph[0].y - 1e-3f), child.name);
                Assert.That(corners.Max(c => c.y), Is.LessThanOrEqualTo(graph[2].y + 1e-3f), child.name);
            }
            Assert.That(graph[0].y, Is.GreaterThan(Corners(Result.RestartButton.transform)[1].y));
        }

        [UnityTest]
        public IEnumerator Snapshot_Victory_SavedToLogs()
        {
            BuildLasers();
            while (!_session.Waves.IsFinished)
            {
                // Дві хвилі з втратами, щоб лінія не лише росла.
                if (_session.Waves.Wave == 8 || _session.Waves.Wave == 9)
                {
                    _session.Waves.StartWaveNow();
                    _session.Lives.Lose(3);
                }
                PassWave();
            }
            yield return SaveSnapshot("graph-victory.png");
        }

        [UnityTest]
        public IEnumerator Snapshot_Defeat_SavedToLogs()
        {
            Struggle(untilWave: 9);
            Lose();
            yield return SaveSnapshot("graph-defeat.png");
        }

        private void BuildLasers()
        {
            _session.Wallet.Add(1000);
            foreach (var x in new[] { 5, 6, 7, 8 })
                Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(x, 6)), Is.True);
        }

        // Із 4-ї хвилі щоразу губить 3 життя.
        private void Struggle(int untilWave)
        {
            while (_session.Waves.Wave < untilWave)
            {
                _session.Waves.StartWaveNow();
                if (_session.Waves.Wave >= 4)
                    _session.Lives.Lose(3);
                PassWave();
            }
        }

        private void Lose()
        {
            _session.Waves.StartWaveNow();
            _session.Lives.Lose(_session.Lives.Current);
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Defeat));
            Assert.That(Result.IsVisible, Is.True);
        }

        private float[] Heights() => Graph.Points.Select(point => point.anchoredPosition.y).ToArray();

        // Відстань між сусідніми точками по вертикалі пропорційна зміні k.
        private void AssertPointsFollowFactor()
        {
            var director = _session.Director;
            var axes = new FactorAxes(director.Range, _session.Waves.TotalWaves);
            var heights = Heights();
            Assert.That(heights, Has.Length.EqualTo(director.FactorByWave.Count));
            for (var i = 0; i < heights.Length; i++)
            {
                var expected = (axes.Y(director.FactorByWave[i]) - axes.Y(director.FactorByWave[0])) * 60f;
                Assert.That(heights[i] - heights[0], Is.EqualTo(expected).Within(1e-2f), $"Хвиля {i + 1}");
            }
        }

        private static Vector3[] Corners(Transform target)
        {
            var corners = new Vector3[4];
            ((RectTransform)target).GetWorldCorners(corners);
            return corners;
        }
    }
}
