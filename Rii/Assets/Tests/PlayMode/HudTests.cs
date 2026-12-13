using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.Enemies;
using Rii.Game.UI;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Інтерфейс рівня справжньою мишею та клавіатурою (GDD: «Керування та інтерфейс»).</summary>
    public sealed class HudTests : InputSceneTestBase
    {
        private static readonly Vector2Int Cell = new Vector2Int(5, 2);

        private Hud Hud => _session.Hud;

        [Test]
        public void ShowsGoldLivesWaveTimer()
        {
            Assert.That(Hud.GoldText, Is.EqualTo("300"));
            Assert.That(Hud.LivesText, Is.EqualTo("20"));
            Assert.That(Hud.WaveText, Is.EqualTo("1 / 15"));
            Assert.That(Hud.PhaseText, Is.EqualTo("Підготовка"));
            Assert.That(Hud.CounterText, Is.EqualTo("0:20"));
        }

        [UnityTest]
        public IEnumerator Values_FollowTheGame()
        {
            _session.Wallet.Add(45);
            _session.Lives.Lose(3);
            _session.Waves.Tick(7.5f);
            yield return null;

            Assert.That(Hud.GoldText, Is.EqualTo("345"));
            Assert.That(Hud.LivesText, Is.EqualTo("17"));
            Assert.That(Hud.CounterText, Is.EqualTo("0:13"));
        }

        [UnityTest]
        public IEnumerator Attack_ShowsEnemiesLeft_ButtonIsOff()
        {
            yield return Click(Hud.StartWaveButton);

            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Attack));
            Assert.That(Hud.PhaseText, Is.EqualTo("Атака, ворогів"));
            Assert.That(Hud.CounterText, Is.EqualTo("10"));
            Assert.That(Hud.StartWaveButton.Style, Is.EqualTo(ButtonStyle.Disabled));
            Assert.That(Hud.StartWaveButton.Text, Is.EqualTo("Хвиля йде"));

            _session.Enemies.Alive.First().TakeDamage(1000f, TowerKind.Laser);
            yield return null;
            Assert.That(Hud.CounterText, Is.EqualTo("9"));
        }

        [UnityTest]
        public IEnumerator CardClick_SelectsTower()
        {
            for (var i = 0; i < Hud.Shop.Cards.Count; i++)
            {
                var card = Hud.Shop.Cards[i];
                yield return Click(card);

                Assert.That(_session.TowerBuilder.Selected, Is.SameAs(_session.TowerConfigs[i]));
                Assert.That(Hud.Shop.Cards.Where(other => other.IsSelected), Is.EqualTo(new[] { card }));
            }
        }

        [UnityTest]
        public IEnumerator KeySelection_IsShownOnCard_RightClickClears()
        {
            yield return Press(_keyboard.digit3Key);
            Assert.That(Hud.Shop.Cards[2].IsSelected, Is.True);

            yield return Press(_mouse.rightButton);
            Assert.That(Hud.Shop.Cards.Any(card => card.IsSelected), Is.False);
        }

        [UnityTest]
        public IEnumerator Cards_GreyOut_WhenNotEnoughGold()
        {
            Assert.That(Hud.Shop.Cards.All(card => card.IsAffordable), Is.True);

            yield return Press(_keyboard.digit4Key);
            yield return ClickCell(Cell);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(150));
            Assert.That(Hud.Shop.Cards.All(card => card.IsAffordable), Is.True, "Рівно на ціну золота вистачає");

            yield return Press(_keyboard.digit1Key);
            yield return ClickCell(Cell + Vector2Int.up);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(50));
            Assert.That(Hud.Shop.Cards.Any(card => card.IsAffordable), Is.False);

            _session.Wallet.Add(60);
            Assert.That(Hud.Shop.Cards[0].IsAffordable, Is.True);
        }

        [UnityTest]
        public IEnumerator ClickOnUi_DoesNotPlaceTower()
        {
            yield return Press(_keyboard.digit1Key);

            // Ставимо камеру так, щоб під карткою опинилося поле.
            _camera.transform.position += Vector3.up * 4f;
            yield return null;
            var card = Hud.Shop.Cards[1];
            var underCard = Rii.Grid.CellMath.CellAt(_camera.ScreenToWorldPoint(TestInput.ScreenPointOf(card)));
            Assert.That(_session.Grid.IsInside(underCard), Is.True, "Тест нічого не перевіряє: під карткою немає поля");

            yield return Click(card);

            Assert.That(_session.Highlighter.HoveredCell, Is.Null);
            Assert.That(_session.TowerBuilder.Towers, Is.Empty);
            Assert.That(_session.TowerBuilder.Selected.Kind, Is.EqualTo(TowerKind.Impulse));
        }

        [UnityTest]
        public IEnumerator SpaceAfterButtonClick_StartsWaveOnly()
        {
            yield return Click(Hud.FastButton);
            Assert.That(_session.Speed.IsFast, Is.True);

            yield return Press(_keyboard.spaceKey);
            yield return Press(_keyboard.enterKey);

            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Attack));
            Assert.That(_session.Speed.IsFast, Is.True, "Пробіл не має натискати кнопку ×2 вдруге");
        }

        [UnityTest]
        public IEnumerator FastKeyAndButton_ChangeTimeScale()
        {
            yield return Press(_keyboard.fKey);
            Assert.That(Time.timeScale, Is.EqualTo(2f));
            Assert.That(Hud.FastButton.Style, Is.EqualTo(ButtonStyle.Active));

            yield return Click(Hud.FastButton);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(Hud.FastButton.Style, Is.EqualTo(ButtonStyle.Normal));
        }

        [UnityTest]
        public IEnumerator Pause_StopsTimer_AndWorksWhilePaused()
        {
            yield return Click(Hud.PauseButton);
            Assert.That(Time.timeScale, Is.Zero);

            var left = _session.Waves.BuildTimeLeft;
            yield return null;
            yield return null;
            Assert.That(_session.Waves.BuildTimeLeft, Is.EqualTo(left));

            yield return Click(Hud.PauseButton);
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator Restart_FromFastGame_StartsAtNormalSpeed()
        {
            yield return Press(_keyboard.fKey);
            _session.Lives.Lose(20);
            Assert.That(Hud.Result.IsVisible, Is.True);
            Assert.That(Hud.Result.Title, Is.EqualTo("Поразка"));

            yield return null;
            yield return Click(Hud.Result.RestartButton);
            yield return null;

            var fresh = Object.FindFirstObjectByType<GameSession>();
            Assert.That(fresh, Is.Not.SameAs(_session));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(fresh.Hud.Result.IsVisible, Is.False);
            Assert.That(fresh.Hud.LivesText, Is.EqualTo("20"));
        }

        [Test]
        public void Hints_OnlyOnWaves1To3()
        {
            Assert.That(Hud.Hint.Text, Does.StartWith("Вибери вежу внизу"));
            for (var wave = 1; wave <= 5; wave++)
            {
                Assert.That(_session.Waves.Wave, Is.EqualTo(wave));
                Assert.That(Hud.Hint.IsVisible, Is.EqualTo(wave <= 3), $"Хвиля {wave}");
                PassWave();
            }
        }

        [UnityTest]
        public IEnumerator Field_NotUnderHud_AtCommonAspects()
        {
            var sizes = new[] { new Vector2Int(1280, 720), new Vector2Int(1920, 1200), new Vector2Int(1024, 768), new Vector2Int(2560, 1080) };
            foreach (var size in sizes)
            {
                var target = new RenderTexture(size.x, size.y, 24);
                _camera.targetTexture = target;
                yield return null;
                yield return null;

                var grid = _session.Grid;
                var scale = HudLayout.ScaleFor(size.x, size.y);
                Vector2 low = _camera.WorldToScreenPoint(new Vector3(-0.5f, -0.5f));
                Vector2 high = _camera.WorldToScreenPoint(new Vector3(grid.Width - 0.5f, grid.Height - 0.5f));

                Assert.That(low.x, Is.GreaterThanOrEqualTo(0f), $"{size}: ліворуч");
                Assert.That(low.y, Is.GreaterThanOrEqualTo(HudLayout.BottomBar * scale), $"{size}: знизу");
                Assert.That(high.x, Is.LessThanOrEqualTo(size.x - HudLayout.SidePanel * scale), $"{size}: праворуч");
                Assert.That(high.y, Is.LessThanOrEqualTo(size.y - HudLayout.TopBar * scale), $"{size}: зверху");

                _camera.targetTexture = null;
                Object.Destroy(target);
            }
        }

        [UnityTest]
        public IEnumerator Snapshots_SavedToLogs()
        {
            yield return SaveSnapshot("hud-wave1.png");

            while (_session.Waves.Wave < 7)
                PassWave();
            _session.Lives.Lose(3);
            BuildMockupDefence();
            SelectTower(TowerKind.Laser);
            _session.Highlighter.enabled = false;
            _session.Highlighter.ShowAt(new Vector2Int(8, 4));
            yield return SaveSnapshot("hud-build.png");

            yield return Press(_keyboard.fKey);
            _session.Waves.StartWaveNow();
            yield return new WaitForSeconds(8f);
            yield return SaveSnapshot("hud-attack.png");

            _session.Lives.Lose(20);
            yield return SaveSnapshot("hud-result.png");
        }

        // Оборона з макета; y на полі росте вгору, а на макеті — вниз.
        private void BuildMockupDefence()
        {
            _session.Wallet.Add(2000);
            Build(TowerKind.Laser, (6, 2), (6, 3), (6, 5), (6, 8), (10, 0), (10, 1), (10, 3), (10, 5));
            Build(TowerKind.Impulse, (6, 4), (10, 2));
            Build(TowerKind.Lag, (6, 6), (10, 4));
            Build(TowerKind.Miner, (6, 7), (12, 2));
            _session.Wallet.TrySpend(_session.Wallet.Gold - 140);
        }

        private void Build(TowerKind kind, params (int x, int row)[] cells)
        {
            SelectTower(kind);
            foreach (var (x, row) in cells)
                Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(x, 8 - row)), Is.True, $"{kind} {x},{row}");
        }

        private void PassWave()
        {
            _session.Waves.StartWaveNow();
            while (_session.Waves.Phase == WavePhase.Attack)
            {
                _session.Waves.Tick(0.5f);
                foreach (var enemy in _session.Enemies.Alive.ToArray())
                    Kill(enemy);
            }
        }

        private static void Kill(Enemy enemy) => enemy.TakeDamage(100000f, TowerKind.Impulse);
    }
}
