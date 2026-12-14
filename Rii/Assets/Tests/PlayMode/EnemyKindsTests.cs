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
    /// <summary>Особливості ворогів із таблиці «Вороги» GDD.</summary>
    public sealed class EnemyKindsTests : Level1TestBase
    {
        private const float Step = 0.05f;

        [Test]
        public void Shield_ResistsLaser_ImpulseDealsFull()
        {
            var hits = new List<EnemyDamage>();
            _session.Events.EnemyDamaged += hits.Add;
            var shield = Spawn(EnemyKind.Shield);

            shield.TakeDamage(10f, TowerKind.Laser);
            Assert.That(shield.HpBar.Fraction, Is.EqualTo(87f / 90f).Within(1e-4f));

            shield.TakeDamage(8f, TowerKind.Impulse);
            Assert.That(shield.HpBar.Fraction, Is.EqualTo(79f / 90f).Within(1e-4f));

            // Директор і статистика рахують справді завдану шкоду.
            Assert.That(hits.Select(hit => hit.Amount), Is.EqualTo(new[] { 3f, 8f }).Within(1e-4f));
        }

        [Test]
        public void Boss_LagSlowsBy25Percent()
        {
            var boss = Spawn(EnemyKind.Boss);
            boss.ApplySlow(0.5f, 1.5f);

            boss.Tick(1f);

            Assert.That(boss.Position.x, Is.EqualTo(0.75f).Within(1e-3f));
        }

        [Test]
        public void Boss_TakesFiveLives()
        {
            var boss = Spawn(EnemyKind.Boss);

            boss.Tick(100f);

            Assert.That(_session.Lives.Current, Is.EqualTo(15));
        }

        [Test]
        public void Jumper_IsFasterThanBit()
        {
            var jumper = Spawn(EnemyKind.Jumper);

            jumper.Tick(2f);

            Assert.That(jumper.Position.x, Is.EqualTo(7f).Within(1e-3f));
        }

        [Test]
        public void SwarmGroup_EightEnemies_EightRewards()
        {
            SkipToWave(6);
            var gold = _session.Wallet.Gold;
            _session.Waves.StartWaveNow();

            // Чекаємо, поки вийде перша група; решту ворогів хвилі прибираємо, щоб не заважали.
            for (var i = 0; i < 1000 && Swarm().Count < 8; i++)
            {
                _session.WaveRunner.Tick(Step);
                foreach (var enemy in Alive().Where(enemy => enemy.Config.Kind != EnemyKind.Swarm))
                {
                    gold += enemy.Config.Reward;
                    enemy.TakeDamage(10000f, TowerKind.Impulse);
                }
            }

            Assert.That(Swarm(), Has.Count.EqualTo(8));
            foreach (var enemy in Swarm())
                enemy.TakeDamage(8f, TowerKind.Impulse);

            Assert.That(Swarm(), Is.Empty);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(gold + 8 * 2));
        }

        [UnityTest]
        public IEnumerator Snapshot_AllEnemies_SavedToLogs()
        {
            EnemyAt(EnemyKind.Boss, 1.5f);
            EnemyAt(EnemyKind.Shield, 4f).TakeDamage(40f, TowerKind.Impulse);
            EnemyAt(EnemyKind.Jumper, 6f);
            BitAt(8f);
            for (var i = 0; i < 8; i++)
                EnemyAt(EnemyKind.Swarm, 10f + i * 0.375f);

            Time.timeScale = 0f;
            try
            {
                yield return SaveSnapshot("level1-enemy-kinds.png");
            }
            finally
            {
                Time.timeScale = 1f;
            }
        }

        private List<Enemy> Alive() => new List<Enemy>(_session.Enemies.Alive);

        private List<Enemy> Swarm() => Alive().Where(enemy => enemy.Config.Kind == EnemyKind.Swarm).ToList();

        private void SkipToWave(int wave)
        {
            for (var i = 0; i < 20000 && _session.Waves.Wave < wave; i++)
            {
                _session.Waves.StartWaveNow();
                _session.WaveRunner.Tick(Step);
                foreach (var enemy in Alive())
                    enemy.TakeDamage(10000f, TowerKind.Impulse);
            }
            Assert.That(_session.Waves.Wave, Is.EqualTo(wave));
        }
    }
}
