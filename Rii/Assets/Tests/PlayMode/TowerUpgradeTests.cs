using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Game.Towers;
using Rii.Game.UI;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Покращення і продаж веж: панель, клавіші U та S, сценарій T6.</summary>
    public sealed class TowerUpgradeTests : InputSceneTestBase
    {
        private static readonly Vector2Int Cell = new Vector2Int(6, 4);

        private TowerPanel Panel => _session.Hud.Tower;

        private Tower Place(TowerKind kind, Vector2Int cell)
        {
            SelectTower(kind);
            Assert.That(_session.TowerBuilder.TryPlace(cell), Is.True);
            _session.TowerBuilder.Deselect();
            Assert.That(_session.TowerBuilder.TryGetTower(cell, out var tower), Is.True);
            return tower;
        }

        [UnityTest]
        public IEnumerator T6_Sell_Returns70Percent_FreesCell_RouteRecalculated()
        {
            Place(TowerKind.Laser, Cell);
            Assert.That(_session.Route, Has.No.Member(Cell));

            yield return ClickCell(Cell);
            Assert.That(Panel.SellButton.Price, Is.EqualTo("+70"));
            yield return Click(Panel.SellButton);

            Assert.That(_session.Wallet.Gold, Is.EqualTo(320));
            Assert.That(_session.Grid.IsBlocked(Cell), Is.False);
            Assert.That(_session.Route, Does.Contain(Cell));
            Assert.That(_session.TowerBuilder.Towers, Is.Empty);
            Assert.That(Panel.IsVisible, Is.False);
            Assert.That(UnityEngine.Object.FindObjectsByType<Tower>(FindObjectsSortMode.None), Is.Empty);

            SelectTower(TowerKind.Impulse);
            Assert.That(_session.TowerBuilder.TryPlace(Cell), Is.True, "На звільненій клітинці знову можна будувати");
        }

        [UnityTest]
        public IEnumerator Upgrade_ByButton_SpendsGold_ShowsNextLevel()
        {
            var tower = Place(TowerKind.Laser, Cell);
            yield return ClickCell(Cell);

            Assert.That(Panel.IsVisible, Is.True);
            Assert.That(Panel.Title, Is.EqualTo("Лазер"));
            Assert.That(Panel.LevelText, Is.EqualTo("рівень 1 з 3"));
            Assert.That(Panel.StatText, Is.EqualTo("Шкода 10 → 14"));
            Assert.That(Panel.UpgradeButton.Price, Is.EqualTo("75"));
            Assert.That(tower.VisiblePips, Is.Zero);

            yield return Click(Panel.UpgradeButton);

            Assert.That(_session.Wallet.Gold, Is.EqualTo(175));
            Assert.That(Panel.LevelText, Is.EqualTo("рівень 2 з 3"));
            Assert.That(Panel.StatText, Is.EqualTo("Шкода 14 → 18"));
            Assert.That(Panel.SellButton.Price, Is.EqualTo("+122"));
            Assert.That(tower.VisiblePips, Is.EqualTo(1));
            Assert.That(_session.TowerBuilder.Towers, Has.Count.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Keys_UpgradeToMax_ThenSell()
        {
            _session.Wallet.Add(1000);
            var tower = Place(TowerKind.Laser, Cell);
            yield return ClickCell(Cell);
            yield return Press(_keyboard.uKey);
            yield return Press(_keyboard.uKey);

            Assert.That(tower.Level.IsMax, Is.True);
            Assert.That(tower.VisiblePips, Is.EqualTo(2));
            Assert.That(Panel.StatText, Is.EqualTo("Шкода 18"));
            Assert.That(Panel.UpgradeButton.gameObject.activeSelf, Is.False);
            var gold = _session.Wallet.Gold;

            yield return Press(_keyboard.uKey);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(gold), "Вище третього рівня немає куди");

            yield return Press(_keyboard.sKey);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(gold + 192));
        }

        [UnityTest]
        public IEnumerator Keys_WithoutOpenTower_DoNothing()
        {
            Place(TowerKind.Laser, Cell);
            yield return PointAt(Cell);
            yield return Press(_keyboard.uKey);
            yield return Press(_keyboard.sKey);

            Assert.That(_session.Wallet.Gold, Is.EqualTo(250));
            Assert.That(_session.TowerBuilder.Towers, Has.Count.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Button_FollowsGold()
        {
            Place(TowerKind.Laser, Cell);
            yield return ClickCell(Cell);
            Assert.That(Panel.UpgradeButton.Style, Is.EqualTo(ButtonStyle.Primary));

            _session.Wallet.TrySpend(176);
            Assert.That(Panel.UpgradeButton.Style, Is.EqualTo(ButtonStyle.Disabled));
            yield return Press(_keyboard.uKey);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(74));

            _session.Wallet.Add(1);
            Assert.That(Panel.UpgradeButton.Style, Is.EqualTo(ButtonStyle.Primary));
        }

        [UnityTest]
        public IEnumerator Panel_ClosesByEscape_RightClick_EmptyCell_Shop()
        {
            Place(TowerKind.Laser, Cell);
            var closings = new Func<IEnumerator>[]
            {
                () => Press(_keyboard.escapeKey),
                () => Press(_mouse.rightButton),
                () => ClickCell(new Vector2Int(1, 1)),
                () => Press(_keyboard.digit2Key),
            };

            foreach (var close in closings)
            {
                yield return ClickCell(Cell);
                Assert.That(Panel.IsVisible, Is.True);
                Assert.That(_session.TowerBuilder.Selected == null, Is.True, "Огляд вежі знімає вибір у магазині");
                yield return close();
                Assert.That(Panel.IsVisible, Is.False);
            }
            Assert.That(_session.Speed.IsPaused, Is.False);
            Assert.That(_session.TowerBuilder.Towers, Has.Count.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator OpenTower_ShowsItsRange()
        {
            Place(TowerKind.Laser, Cell);
            yield return ClickCell(Cell);
            yield return PointAt(new Vector2Int(1, 1));

            Assert.That(_session.RangeIndicator.IsVisible, Is.True);
            Assert.That(_session.RangeIndicator.Radius, Is.EqualTo(3f));
        }

        [UnityTest]
        public IEnumerator Panel_StaysInsideField_InEveryCorner()
        {
            _session.Wallet.Add(2000);
            foreach (var cell in new[]
                     {
                         new Vector2Int(0, 0), new Vector2Int(0, 8), new Vector2Int(15, 0), new Vector2Int(15, 8),
                         new Vector2Int(8, 4),
                     })
            {
                var tower = Place(TowerKind.Miner, cell);
                Assert.That(_session.Inspector.Inspect(cell), Is.True);
                yield return null;

                var inner = Corners(Panel.Rect);
                var outer = Corners(Panel.Area);
                Assert.That(inner.xMin, Is.GreaterThanOrEqualTo(outer.xMin - 0.01f), $"{cell}");
                Assert.That(inner.yMin, Is.GreaterThanOrEqualTo(outer.yMin - 0.01f), $"{cell}");
                Assert.That(inner.xMax, Is.LessThanOrEqualTo(outer.xMax + 0.01f), $"{cell}");
                Assert.That(inner.yMax, Is.LessThanOrEqualTo(outer.yMax + 0.01f), $"{cell}");
                Assert.That(inner.Contains((Vector2)tower.transform.position), Is.False, $"Панель закрила вежу {cell}");
            }
        }

        [Test]
        public void UpgradedTowers_HitHarder_SlowMore()
        {
            _session.Wallet.Add(1000);
            var laser = Place(TowerKind.Laser, new Vector2Int(5, 5));
            laser.Upgrade();
            var shield = EnemyAt(EnemyKind.Boss, 5f);
            var damage = 0f;
            shield.Damaged += hit => damage += hit.Amount;
            laser.Tick(0f);
            Assert.That(damage, Is.EqualTo(14f).Within(1e-3f));

            var lag = Place(TowerKind.Lag, new Vector2Int(5, 3));
            lag.Upgrade();
            lag.Upgrade();
            lag.Tick(0f);
            var from = shield.Position.x;
            shield.Tick(1f);
            // Бос ігнорує половину з 90%, а його швидкість — 1 клітинка за секунду.
            Assert.That(shield.Position.x - from, Is.EqualTo(0.55f).Within(1e-3f));
        }

        [Test]
        public void SellDuringAttack_EveryKindReachesCore()
        {
            _session.Wallet.Add(2000);
            var wall = Enumerable.Range(1, 7).Select(y => Place(TowerKind.Miner, new Vector2Int(6, y))).ToList();
            var enemies = Enum.GetValues(typeof(EnemyKind)).Cast<EnemyKind>().Select(Spawn).ToList();
            foreach (var enemy in enemies)
                enemy.Tick(3.5f / enemy.Config.Speed);

            foreach (var tower in wall.Take(4))
            {
                Assert.That(_session.Inspector.Inspect(tower.Cell), Is.True);
                Assert.That(_session.Inspector.TrySell(), Is.True);
            }

            foreach (var enemy in enemies)
            {
                var cells = new List<Vector2Int>();
                for (var i = 0; i < 1000 && enemy.IsAlive; i++)
                {
                    enemy.Tick(0.05f);
                    cells.Add(enemy.CurrentCell);
                }
                Assert.That(enemy.IsAlive, Is.False, $"{enemy.Config.DisplayName} застряг");
                Assert.That(cells.Any(_session.Grid.IsBlocked), Is.False);
            }
        }

        [UnityTest]
        public IEnumerator AfterDefeat_PanelClosed_NothingSold()
        {
            Place(TowerKind.Laser, Cell);
            yield return ClickCell(Cell);
            _session.Lives.Lose(20);
            yield return null;

            Assert.That(Panel.IsVisible, Is.False);
            Assert.That(_session.Inspector.Inspect(Cell), Is.False);
            yield return Press(_keyboard.sKey);
            Assert.That(_session.TowerBuilder.Towers, Has.Count.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Snapshot_Panel_SavedToLogs()
        {
            _session.Wallet.Add(700);
            Place(TowerKind.Impulse, Cell).Upgrade();
            for (var y = 1; y < 4; y++)
                Place(TowerKind.Laser, new Vector2Int(6, y));
            _session.Inspector.Inspect(Cell);
            yield return SaveSnapshot("tower-panel.png");
        }

        private static Rect Corners(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        }
    }
}
