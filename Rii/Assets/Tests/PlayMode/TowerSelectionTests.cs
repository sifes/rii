using System.Collections;
using NUnit.Framework;
using Rii.Game.Towers;
using Rii.Game.Visual;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Вибір і розміщення веж справжніми натисканнями (GDD: «Керування»).</summary>
    public sealed class TowerSelectionTests : InputSceneTestBase
    {
        private static readonly Vector2Int Cell = new Vector2Int(5, 2);

        [UnityTest]
        public IEnumerator Start_NothingSelected_ClickPlacesNothing()
        {
            Assert.That(_session.TowerBuilder.Selected == null, Is.True);

            yield return ClickCell(Cell);

            Assert.That(_session.Highlighter.HoveredCell, Is.EqualTo(Cell));
            Assert.That(_session.Highlighter.CurrentColor, Is.EqualTo(Palette.Hover));
            Assert.That(_session.TowerBuilder.Towers, Is.Empty);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(300));
        }

        [UnityTest]
        public IEnumerator Key1_ThenClick_PlacesLaser()
        {
            yield return Press(_keyboard.digit1Key);
            yield return ClickCell(Cell);

            AssertPlaced<LaserTower>(Cell);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(200));
        }

        [UnityTest]
        public IEnumerator Key2_ThenClick_PlacesImpulse()
        {
            yield return Press(_keyboard.digit2Key);
            yield return ClickCell(Cell);

            AssertPlaced<ImpulseTower>(Cell);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(150));
        }

        [UnityTest]
        public IEnumerator Keys3And4_SelectLagAndMiner()
        {
            yield return Press(_keyboard.digit3Key);
            Assert.That(_session.TowerBuilder.Selected.Kind, Is.EqualTo(TowerKind.Lag));

            yield return Press(_keyboard.digit4Key);
            Assert.That(_session.TowerBuilder.Selected.Kind, Is.EqualTo(TowerKind.Miner));

            // Майнер не стріляє, тож кола дальності в нього немає.
            yield return PointAt(Cell);
            Assert.That(_session.RangeIndicator.IsVisible, Is.False);
        }

        [UnityTest]
        public IEnumerator SelectionStays_SecondClickPlacesAnother()
        {
            yield return Press(_keyboard.digit1Key);
            yield return ClickCell(Cell);
            yield return ClickCell(Cell + Vector2Int.right);

            Assert.That(_session.TowerBuilder.Towers, Has.Count.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator RightClick_Deselects()
        {
            var changes = 0;
            _session.TowerBuilder.SelectionChanged += () => changes++;

            yield return Press(_keyboard.digit1Key);
            yield return PointAt(Cell);
            Assert.That(_session.Highlighter.CurrentColor, Is.EqualTo(Palette.Allowed));

            yield return Press(_mouse.rightButton);
            yield return ClickCell(Cell);

            Assert.That(_session.TowerBuilder.Selected == null, Is.True);
            Assert.That(changes, Is.EqualTo(2));
            Assert.That(_session.TowerBuilder.Towers, Is.Empty);
        }

        [UnityTest]
        public IEnumerator SelectedTower_ShowsItsRangeUnderCursor()
        {
            yield return PointAt(Cell);
            Assert.That(_session.RangeIndicator.IsVisible, Is.False);

            yield return Press(_keyboard.digit2Key);

            Assert.That(_session.RangeIndicator.IsVisible, Is.True);
            Assert.That(_session.RangeIndicator.Radius, Is.EqualTo(2.5f));
        }

        [UnityTest]
        public IEnumerator Space_StartsWave()
        {
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Build));

            yield return Press(_keyboard.spaceKey);

            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Attack));
        }

        private void AssertPlaced<T>(Vector2Int cell) where T : Tower
        {
            Assert.That(_session.TowerBuilder.TryGetTower(cell, out var tower), Is.True, $"На {cell} немає вежі");
            Assert.That(tower, Is.InstanceOf<T>());
        }
    }
}
