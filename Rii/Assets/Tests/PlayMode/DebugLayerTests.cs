using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Game.Debugging;
using Rii.Game.UI;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>F3 показує те саме, що знає Рій, і не заважає грати.</summary>
    public sealed class DebugLayerTests : InputSceneTestBase
    {
        private DebugLayer Layer => _session.DebugLayer;

        [UnityTest]
        public IEnumerator F3_TogglesBothParts_EvenOnPause()
        {
            Assert.That(Layer.Heat.IsVisible, Is.False);
            Assert.That(Layer.Journal.gameObject.activeSelf, Is.False);

            yield return Press(_keyboard.f3Key);
            Assert.That(Layer.Heat.IsVisible, Is.True);
            Assert.That(Layer.Journal.gameObject.activeSelf, Is.True);

            _session.Speed.SetPaused(true);
            yield return Press(_keyboard.f3Key);
            Assert.That(Layer.IsVisible, Is.False);
        }

        [Test]
        public void Heat_ShowsDangerAfterWave()
        {
            Layer.SetVisible(true);
            Assert.That(Layer.Heat.HotCount, Is.Zero);

            _session.Events.RaiseEnemyDamaged(new EnemyDamage(new Vector2Int(5, 4), TowerKind.Laser, 100f));
            _session.Events.RaiseEnemyDamaged(new EnemyDamage(new Vector2Int(6, 4), TowerKind.Laser, 40f));
            Assert.That(Layer.Heat.HotCount, Is.Zero, "Поки хвиля йде, Рій ще не навчився");

            PassWave();
            Assert.That(Layer.Heat.HotCount, Is.GreaterThanOrEqualTo(2));
        }

        [Test]
        public void Journal_GetsRowPerWave_AndKeepsFive()
        {
            Layer.SetVisible(true);
            Assert.That(Layer.Journal.RowText(0), Is.Empty);

            PassWave();
            Assert.That(Layer.Journal.RowText(0), Does.StartWith("1 ").And.Contain(" 1,00 "));
            Assert.That(Layer.Journal.RowText(1), Is.Empty);

            for (var i = 0; i < 6; i++)
                PassWave();
            Assert.That(Layer.Journal.RowText(0), Does.StartWith("3 "));
            Assert.That(Layer.Journal.RowText(JournalPanel.Rows - 1), Does.StartWith("7 "));
        }

        [Test]
        public void Journal_CounterMatchesIntentPanel()
        {
            for (var i = 0; i < 5; i++)
                PassWave(TowerKind.Laser);

            var counter = _session.Journal.Entries.Last().Counter;
            Assert.That(counter, Is.Not.Null);
            Assert.That(_session.Hud.Intents.WaveText, Does.Contain(counter));
        }

        [UnityTest]
        public IEnumerator Journal_DoesNotBlockClicks()
        {
            yield return Press(_keyboard.f3Key);
            SelectTower(TowerKind.Laser);

            yield return ClickCell(new Vector2Int(2, 1));
            Assert.That(_session.TowerBuilder.TryGetTower(new Vector2Int(2, 1), out _), Is.True);
        }

        [UnityTest]
        public IEnumerator Snapshot_DebugLayer_SavedToLogs()
        {
            _session.Wallet.Add(3000);
            SelectTower(TowerKind.Laser);
            for (var y = 1; y < 8; y++)
                _session.TowerBuilder.TryPlace(new Vector2Int(6, y));
            _session.TowerBuilder.Deselect();
            for (var wave = 0; wave < 6; wave++)
            {
                _session.Waves.StartWaveNow();
                while (_session.Waves.Phase == WavePhase.Attack)
                {
                    _session.Waves.Tick(0.1f);
                    foreach (var enemy in _session.Enemies.Alive.ToArray())
                        enemy.Tick(0.1f);
                    foreach (var tower in _session.TowerBuilder.Towers)
                        tower.Tick(0.1f);
                }
            }

            Layer.SetVisible(true);
            yield return new WaitForSeconds(0.7f);
            yield return SaveSnapshot("debug-layer.png");
        }
    }
}
