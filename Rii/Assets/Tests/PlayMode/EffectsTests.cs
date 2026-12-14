using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Game;
using Rii.Game.Effects;
using Rii.Waves;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Постріли світять, загиблі розсипаються, а запас ефектів не росте.</summary>
    public sealed class EffectsTests : Level1TestBase
    {
        private LevelEffects Effects => _session.Effects;

        [Test]
        public void LaserShot_FlashesAndFades()
        {
            _session.TowerBuilder.TryPlace(new Vector2Int(4, 3));
            BitAt(4f);

            _session.TowerBuilder.Towers.First().Tick(0.02f);
            Assert.That(Effects.Flashes.ActiveCount, Is.EqualTo(1));

            Effects.Flashes.Tick(1f);
            Assert.That(Effects.Flashes.ActiveCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Death_ShowsBurst_ThenDisappears()
        {
            BitAt(4f).TakeDamage(1000f, TowerKind.Laser);
            Assert.That(Effects.Bursts.ActiveCount, Is.EqualTo(1));
            yield return null;
            Assert.That(Effects.Bursts.ParticleCount, Is.GreaterThan(0));

            yield return new WaitForSeconds(0.8f);
            Assert.That(Effects.Bursts.ActiveCount, Is.Zero);
            Assert.That(Effects.Bursts.ParticleCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator HundredsOfEvents_DoNotGrowPools()
        {
            var children = Effects.GetComponentsInChildren<Transform>(true).Length;
            for (var i = 0; i < 300; i++)
            {
                _session.Events.RaiseEnemyKilled(new EnemyDeath(EnemyKind.Swarm, new Vector2(i % 16, i % 9)));
                _session.Events.RaiseTowerActed(new TowerAction(TowerKind.Impulse, Vector2.zero, Vector2.one));
            }
            yield return null;

            Assert.That(Effects.GetComponentsInChildren<Transform>(true), Has.Length.EqualTo(children));
            Assert.That(Effects.Flashes.ActiveCount, Is.EqualTo(FlashPool.Capacity));
            Assert.That(Effects.Bursts.ActiveCount, Is.EqualTo(DeathBursts.Capacity));
            Assert.That(Effects.Bursts.ParticleCount, Is.LessThanOrEqualTo(DeathBursts.MaxParticles));
        }

        [UnityTest]
        public IEnumerator LevelEnd_LetsEffectsFinish()
        {
            BitAt(4f).TakeDamage(1000f, TowerKind.Laser);
            _session.Lives.Lose(20);
            Assert.That(_session.Waves.IsFinished, Is.True);

            yield return new WaitForSecondsRealtime(0.8f);
            Assert.That(Effects.Bursts.ActiveCount, Is.Zero);
            Assert.That(Effects.Bursts.ParticleCount, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Pause_FreezesBurst()
        {
            BitAt(4f).TakeDamage(1000f, TowerKind.Laser);
            _session.Speed.SetPaused(true);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(Effects.Bursts.ActiveCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Restart_StartsClean()
        {
            BitAt(4f).TakeDamage(1000f, TowerKind.Laser);
            _session.Restart();
            yield return null;
            yield return null;

            var effects = Object.FindFirstObjectByType<GameSession>().Effects;
            Assert.That(effects.Bursts.ActiveCount, Is.Zero);
            Assert.That(effects.Flashes.ActiveCount, Is.Zero);
            Assert.That(effects.Bursts.ParticleCount, Is.Zero);
        }

        [Test]
        public void Bloom_IsOn_AndIgnoresInterface()
        {
            Assert.That(_camera.GetUniversalAdditionalCameraData().renderPostProcessing, Is.True);
            Assert.That(Object.FindFirstObjectByType<Volume>().sharedProfile.TryGet<Bloom>(out var bloom), Is.True);
            Assert.That(bloom.intensity.value, Is.GreaterThan(0f));
            // М'який поріг починається з половини: білий інтерфейс має лишитися нижче.
            Assert.That(Mathf.GammaToLinearSpace(bloom.threshold.value) * 0.5f, Is.GreaterThanOrEqualTo(1f));
        }

        [UnityTest]
        public IEnumerator Snapshot_Effects_SavedToLogs()
        {
            _session.Wallet.Add(2000);
            SelectTower(TowerKind.Laser);
            _session.TowerBuilder.TryPlace(new Vector2Int(4, 3));
            SelectTower(TowerKind.Impulse);
            _session.TowerBuilder.TryPlace(new Vector2Int(8, 5));
            SelectTower(TowerKind.Lag);
            _session.TowerBuilder.TryPlace(new Vector2Int(11, 5));
            SelectTower(TowerKind.Miner);
            _session.TowerBuilder.TryPlace(new Vector2Int(13, 2));
            _session.TowerBuilder.Deselect();
            BitAt(5f);
            EnemyAt(EnemyKind.Shield, 8f);
            EnemyAt(EnemyKind.Boss, 11f);
            foreach (var tower in _session.TowerBuilder.Towers)
                tower.Tick(0.02f);
            BitAt(2f).TakeDamage(1000f, TowerKind.Laser);
            EnemyAt(EnemyKind.Jumper, 6f).TakeDamage(1000f, TowerKind.Laser);

            // Кілька кадрів, щоб уламки встигли розлетітися.
            yield return new WaitForSeconds(0.06f);
            Time.timeScale = 0f;
            yield return SaveSnapshot("effects.png");
            Time.timeScale = 1f;
        }
    }
}
