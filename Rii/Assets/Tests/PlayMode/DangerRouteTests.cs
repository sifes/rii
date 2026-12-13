using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Game.Enemies;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Рій обходить клітинки, де зазнав шкоди, і кожен тип — по-своєму.</summary>
    public sealed class DangerRouteTests : Level1TestBase
    {
        private const float Step = 0.02f;
        private const int MaxSteps = 5000;
        private const int DangerX = 7;

        private static readonly Vector2Int Danger = new Vector2Int(DangerX, 4);

        [Test]
        public void AfterWave_BitAndSwarmAvoidDanger_OthersGoStraight()
        {
            Assert.That(_session.Route, Does.Contain(Danger));

            MakeDangerous();

            Assert.That(_session.Route, Has.No.Member(Danger));
            Assert.That(_session.RoutePreview.VisibleDots, Is.EqualTo(_session.Route.Count * 2 - 1));
            Assert.That(PathOf(EnemyKind.Bit), Is.EqualTo(_session.Route), "Біт має йти точно за пунктиром");
            Assert.That(PathOf(EnemyKind.Swarm), Is.EqualTo(_session.Route));
            Assert.That(PathOf(EnemyKind.Jumper), Does.Contain(Danger));
            Assert.That(PathOf(EnemyKind.Boss), Does.Contain(Danger));
        }

        [Test]
        public void DuringAttack_RouteStaysAsPromised()
        {
            var promised = _session.Route.ToArray();
            _session.Waves.StartWaveNow();
            _session.Waves.Tick(0.1f);

            var bit = _session.Enemies.Alive.Single();
            bit.Tick(DangerX / bit.Config.Speed);
            bit.TakeDamage(20f, TowerKind.Laser);

            Assert.That(PathOf(EnemyKind.Bit), Is.EqualTo(promised));
        }

        [Test]
        public void T2_TowerDuringAttack_EveryKindReachesCore()
        {
            MakeDangerous();
            var enemies = Enum.GetValues(typeof(EnemyKind)).Cast<EnemyKind>().Select(Spawn).ToList();
            foreach (var enemy in enemies)
                enemy.Tick(2.5f / enemy.Config.Speed);

            foreach (var cell in new[] { new Vector2Int(6, 4), new Vector2Int(6, 5) })
                Assert.That(_session.TowerBuilder.TryPlace(cell), Is.True);

            foreach (var enemy in enemies)
                Assert.That(Walk(enemy).Any(_session.Grid.IsBlocked), Is.False);
            Assert.That(_session.Enemies.Alive, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Restart_ForgetsDanger()
        {
            MakeDangerous();

            _session.Restart();
            yield return null;
            yield return null;
            AfterLoad();

            Assert.That(_session.Navigator.Danger.DangerAt(Danger), Is.Zero);
            Assert.That(_session.Route, Does.Contain(Danger));
        }

        [UnityTest]
        public IEnumerator Snapshot_LasersPushRouteAway_SavedToLogs()
        {
            foreach (var cell in new[] { new Vector2Int(6, 5), new Vector2Int(8, 5) })
                Assert.That(_session.TowerBuilder.TryPlace(cell), Is.True);
            var before = _session.Route.ToArray();

            _session.Waves.StartWaveNow();
            for (var i = 0; i < 20000 && _session.Waves.Phase == WavePhase.Attack; i++)
            {
                _session.WaveRunner.Tick(Step);
                foreach (var enemy in _session.Enemies.Alive.ToArray())
                    enemy.Tick(Step);
                foreach (var tower in _session.TowerBuilder.Towers)
                    tower.Tick(Step);
            }

            Assert.That(_session.Waves.Wave, Is.EqualTo(2));
            Assert.That(_session.Route, Is.Not.EqualTo(before), "Після бою маршрут має змінитися");
            yield return SaveSnapshot("danger-route.png");
        }

        /// <summary>Проводить хвилю 1, усю шкоду якої завдано на одній клітинці.</summary>
        private void MakeDangerous()
        {
            _session.Waves.StartWaveNow();
            while (_session.Waves.Phase == WavePhase.Attack)
            {
                _session.Waves.Tick(0.5f);
                foreach (var enemy in _session.Enemies.Alive.ToArray())
                {
                    enemy.Tick(DangerX / enemy.Config.Speed);
                    enemy.TakeDamage(1000f, TowerKind.Laser);
                }
            }
            Assert.That(_session.Navigator.Danger.DangerAt(Danger), Is.EqualTo(100f));
        }

        private List<Vector2Int> PathOf(EnemyKind kind) => Walk(Spawn(kind));

        /// <summary>Доводить ворога до Ядра й повертає пройдені клітинки.</summary>
        private static List<Vector2Int> Walk(Enemy enemy)
        {
            var reached = false;
            enemy.ReachedCore += _ => reached = true;
            var cells = new List<Vector2Int> { enemy.CurrentCell };
            for (var i = 0; i < MaxSteps && !reached; i++)
            {
                enemy.Tick(Step);
                if (enemy.CurrentCell != cells[cells.Count - 1])
                    cells.Add(enemy.CurrentCell);
            }

            Assert.That(reached, Is.True, $"{enemy.Config.DisplayName} застряг");
            return cells;
        }
    }
}
