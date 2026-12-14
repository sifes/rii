using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Audio;
using Rii.Game;
using Rii.Game.Audio;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Кожна подія рівня має свій звук, а налаштування справді керують мікшером.</summary>
    public sealed class LevelSoundsTests : InputSceneTestBase
    {
        private static readonly Vector2Int Cell = new Vector2Int(6, 5);

        private readonly List<SoundId> _played = new List<SoundId>();

        private SoundPlayer Sounds => _session.Sounds;

        protected override void AfterLoad()
        {
            base.AfterLoad();
            _played.Clear();
            Sounds.Played += _played.Add;
        }

        [UnityTest]
        public IEnumerator TowerActions_AreHeard()
        {
            SelectTower(TowerKind.Laser);
            _session.TowerBuilder.TryPlace(Cell);
            _session.Inspector.Inspect(Cell);
            _session.Inspector.TryUpgrade();
            BitAt(6f);
            _session.TowerBuilder.Towers.First().Tick(0f);
            _session.Inspector.TrySell();

            Assert.That(_played, Is.EqualTo(new[] { SoundId.Build, SoundId.Upgrade, SoundId.Laser, SoundId.Sell }));
            yield return null;
        }

        [Test]
        public void EveryTowerKind_HasOwnSound()
        {
            _session.Wallet.Add(1000);
            var x = 4;
            foreach (var kind in new[] { TowerKind.Impulse, TowerKind.Lag, TowerKind.Miner })
            {
                SelectTower(kind);
                _session.TowerBuilder.TryPlace(new Vector2Int(x++, 5));
            }
            EnemyAt(EnemyKind.Boss, 5f);
            foreach (var tower in _session.TowerBuilder.Towers)
                tower.Tick(5f);

            Assert.That(_played, Is.SupersetOf(new[] { SoundId.Impulse, SoundId.Lag, SoundId.Miner }));
        }

        [Test]
        public void Deaths_AndCoreHit_AreHeard()
        {
            SpawnBit().TakeDamage(1000f, TowerKind.Laser);
            Spawn(EnemyKind.Boss).TakeDamage(1e6f, TowerKind.Impulse);
            SpawnBit().Tick(60f);

            Assert.That(_played, Is.EqualTo(new[] { SoundId.EnemyDown, SoundId.BossDown, SoundId.CoreHit }));
        }

        [UnityTest]
        public IEnumerator ManyShotsAtOnce_SoundOnce()
        {
            for (var i = 0; i < 40; i++)
                _session.Events.RaiseTowerActed(new TowerAction(TowerKind.Laser, Vector2.zero, Vector2.one));

            Assert.That(_played, Is.EqualTo(new[] { SoundId.Laser }));
            yield return null;
        }

        [UnityTest]
        public IEnumerator WaveSignal_ThreeSecondsBefore_OncePerWave()
        {
            _session.Waves.Tick(16.5f);
            yield return null;
            Assert.That(_played, Is.Empty);

            _session.Waves.Tick(0.6f);
            yield return null;
            yield return null;
            Assert.That(_played, Is.EqualTo(new[] { SoundId.WaveSoon }));

            _session.Waves.StartWaveNow();
            Assert.That(_played, Is.EqualTo(new[] { SoundId.WaveSoon }));
        }

        [UnityTest]
        public IEnumerator EarlyStart_SignalsAtOnce()
        {
            yield return Press(_keyboard.spaceKey);
            Assert.That(_played, Is.EqualTo(new[] { SoundId.WaveSoon }));
        }

        [Test]
        public void Defeat_IsHeard()
        {
            _session.Lives.Lose(20);
            Assert.That(_played, Is.EqualTo(new[] { SoundId.CoreHit, SoundId.Defeat }).Or.EqualTo(new[] { SoundId.Defeat, SoundId.CoreHit }));
        }

        [UnityTest]
        public IEnumerator Pressing_MusicIsFaster_RestartCalmsDown()
        {
            Assert.That(Sounds.MusicPitch, Is.EqualTo(1f));
            for (var i = 0; i < 3; i++)
                PassWave();
            // Після навчальних хвиль оборона без утрат і з запасом дає «Натиск».
            _session.Wallet.Add(5000);
            SelectTower(TowerKind.Laser);
            for (var x = 2; x < 14; x++)
                _session.TowerBuilder.TryPlace(new Vector2Int(x, 6));
            PassWave();
            Assert.That(_session.Director.Mood, Is.EqualTo(SwarmMood.Pressing));
            yield return null;

            Assert.That(Sounds.TargetPitch, Is.EqualTo(1.08f).Within(1e-4f));
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.That(Sounds.MusicPitch, Is.GreaterThan(1f));

            _session.Restart();
            yield return null;
            yield return null;
            Assert.That(Object.FindFirstObjectByType<GameSession>().Sounds.MusicPitch, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator Sliders_ControlMixer_ZeroIsSilence()
        {
            yield return null;
            var mixer = _session.Sounds.GetComponents<AudioSource>()[0].outputAudioMixerGroup.audioMixer;
            Assert.That(Level(mixer, SoundBank.MusicParameter), Is.EqualTo(VolumeCurve.ToDecibels(0.7f)).Within(0.1f));

            _session.Settings.MusicVolume = 0.5f;
            Assert.That(Level(mixer, SoundBank.MusicParameter), Is.EqualTo(-6f).Within(0.1f));
            Assert.That(_played, Is.Empty, "Повзунок музики не клацає");

            _session.Settings.MusicVolume = 0f;
            Assert.That(Sounds.IsMusicMuted, Is.True);

            _session.Settings.EffectsVolume = 0.1f;
            Assert.That(Level(mixer, SoundBank.EffectsParameter), Is.EqualTo(-20f).Within(0.1f));
            Assert.That(_played, Is.EqualTo(new[] { SoundId.Click }), "Гучність ефектів чути одразу");
        }

        [UnityTest]
        public IEnumerator PauseButton_Clicks_MusicGoesOn()
        {
            yield return Click(_session.Hud.PauseButton);

            Assert.That(_played, Is.EqualTo(new[] { SoundId.Click }));
            Assert.That(_session.Speed.IsPaused, Is.True);
            Assert.That(Sounds.IsMusicMuted, Is.False);
        }

        private static float Level(UnityEngine.Audio.AudioMixer mixer, string parameter)
        {
            Assert.That(mixer.GetFloat(parameter, out var value), Is.True);
            return value;
        }
    }
}
