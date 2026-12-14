using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.Enemies;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Хвилі на сцені: спавн, бонус, перемога, поразка й новий рівень.</summary>
    public sealed class WaveSceneTests : Level1TestBase
    {
        private const float Step = 0.05f;
        private const int MaxSteps = 20000;

        [Test]
        public void Wave1_WithoutTowers_TenBitsTakeTenLives_ThenBuildWave2()
        {
            var spawned = 0;
            _session.Waves.SpawnRequested += _ => spawned++;

            _session.Waves.StartWaveNow();
            RunWhile(WavePhase.Attack);

            Assert.That(spawned, Is.EqualTo(10));
            Assert.That(_session.Lives.Current, Is.EqualTo(10));
            Assert.That(_session.Wallet.Gold, Is.EqualTo(375));
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(_session.Waves.Wave, Is.EqualTo(2));
        }

        [Test]
        public void TwentyBitsPassed_Defeat_FieldFrozen()
        {
            while (!_session.Waves.IsFinished)
            {
                _session.Waves.StartWaveNow();
                RunWhile(WavePhase.Attack);
            }

            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Defeat));
            Assert.That(_session.Waves.Wave, Is.EqualTo(2));
            Assert.That(_session.Lives.Current, Is.Zero);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(375), "За програну хвилю бонусу немає");
            Assert.That(_session.Enemies.Alive, Is.Not.Empty);
            foreach (var enemy in _session.Enemies.Alive)
                Assert.That(enemy.enabled, Is.False);

            var free = new Vector2Int(5, 5);
            Assert.That(_session.TowerBuilder.CanPlace(free), Is.False);
            Assert.That(_session.TowerBuilder.TryPlace(free), Is.False);
        }

        [Test]
        public void AllWavesCleared_Victory()
        {
            var killed = 0;
            _session.Events.EnemyKilled += _ => killed++;
            var bosses = 0;
            _session.Waves.SpawnRequested += kind => bosses += kind == EnemyKind.Boss ? 1 : 0;

            while (!_session.Waves.IsFinished)
            {
                _session.Waves.StartWaveNow();
                RunWhile(WavePhase.Attack, killAtOnce: true);
            }

            // Усіх убито «Лазером», тож із 4-ї хвилі контрпік заміняє частину Бітів Щитами.
            // Разом за 15 хвиль: 515 ворогів, нагород на 2592 золота. Веж немає, тому k = 1.
            Assert.That(killed, Is.EqualTo(515));
            Assert.That(bosses, Is.EqualTo(1));
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Victory));
            Assert.That(_session.Wallet.Gold, Is.EqualTo(350 + 2592 + 15 * 25));
            Assert.That(_session.Lives.Current, Is.EqualTo(20));
        }

        [Test]
        public void TowerDuringAttack_IsAllowed()
        {
            _session.Waves.StartWaveNow();

            Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(6, 4)), Is.True);
        }

        [Test]
        public void BitOutsideWave_DoesNotCountForWave()
        {
            _session.Waves.StartWaveNow();
            var extra = SpawnBit();

            extra.TakeDamage(100f, TowerKind.Laser);
            RunWhile(WavePhase.Attack);

            Assert.That(_session.Lives.Current, Is.EqualTo(10));
            Assert.That(_session.Waves.Wave, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator Waves_RunByThemselves()
        {
            yield return new WaitForSeconds(0.5f);
            Assert.That(_session.Waves.BuildTimeLeft, Is.LessThan(19.8f));

            _session.Waves.StartWaveNow();
            yield return new WaitForSeconds(1.2f);
            Assert.That(_session.Enemies.Alive, Has.Count.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator Restart_AfterDefeat_StartsFresh()
        {
            _session.TowerBuilder.TryPlace(new Vector2Int(6, 4));
            _session.Waves.StartWaveNow();
            _session.Lives.Lose(20);
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Defeat));

            _session.Restart();
            yield return null;
            yield return null;

            var fresh = Object.FindFirstObjectByType<GameSession>();
            Assert.That(fresh, Is.Not.SameAs(_session));
            Assert.That(fresh.Waves.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(fresh.Waves.Wave, Is.EqualTo(1));
            Assert.That(fresh.Wallet.Gold, Is.EqualTo(350));
            Assert.That(fresh.Lives.Current, Is.EqualTo(20));
            Assert.That(fresh.TowerBuilder.Towers, Is.Empty);
            Assert.That(fresh.Enemies.Alive, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Snapshot_Wave_SavedToLogs()
        {
            _session.TowerBuilder.TryPlace(new Vector2Int(6, 4));
            _session.TowerBuilder.TryPlace(new Vector2Int(6, 5));
            _session.Waves.StartWaveNow();
            for (var i = 0; i < 90; i++)
                Advance(killAtOnce: false);

            yield return SaveSnapshot("level1-wave.png");
        }

        private void RunWhile(WavePhase phase, bool killAtOnce = false)
        {
            for (var i = 0; i < MaxSteps && _session.Waves.Phase == phase; i++)
                Advance(killAtOnce);
            Assert.That(_session.Waves.Phase, Is.Not.EqualTo(phase), "Фаза не закінчилася");
        }

        private void Advance(bool killAtOnce)
        {
            _session.WaveRunner.Tick(Step);
            foreach (var enemy in new List<Enemy>(_session.Enemies.Alive))
            {
                // Після кінця рівня в грі вороги стоять: їхній Update вимкнено.
                if (!enemy.enabled)
                    continue;
                if (killAtOnce)
                    enemy.TakeDamage(10000f, TowerKind.Laser);
                else
                    enemy.Tick(Step);
            }
            foreach (var tower in _session.TowerBuilder.Towers)
                tower.Tick(Step);
        }
    }
}
