using System;
using System.Linq;
using NUnit.Framework;
using Rii.Audio;
using Rii.Game.Audio;
using UnityEditor;

namespace Rii.Tests
{
    /// <summary>Банк звуків, з яким іде гра: жодного порожнього місця.</summary>
    public sealed class SoundBankTests
    {
        private SoundBank _bank;

        [SetUp]
        public void Load() => _bank = AssetDatabase.LoadAssetAtPath<SoundBank>("Assets/Data/SoundBank.asset");

        [Test]
        public void EverySound_HasClip([Values] SoundId id)
        {
            var entry = _bank.Find(id);

            Assert.That(entry, Is.Not.Null);
            Assert.That(entry.volume, Is.InRange(0.05f, 1f));
            Assert.That(entry.clip.length, Is.InRange(0.03f, 3f));
        }

        [Test]
        public void Sounds_HaveNoDuplicates() =>
            Assert.That(_bank.Sounds.Select(entry => entry.id), Is.EquivalentTo(Enum.GetValues(typeof(SoundId))));

        [Test]
        public void Music_IsLongEnoughToLoop()
        {
            Assert.That(_bank.MenuMusic.length, Is.GreaterThan(15f));
            Assert.That(_bank.GameMusic.length, Is.GreaterThan(30f));
            Assert.That(_bank.PressingPitch, Is.EqualTo(1.08f).Within(1e-4f));
        }

        [Test]
        public void Mixer_HasBothVolumes()
        {
            Assert.That(_bank.MusicGroup.name, Is.EqualTo("Music"));
            Assert.That(_bank.EffectsGroup.name, Is.EqualTo("Effects"));
            Assert.That(_bank.MusicGroup.audioMixer.GetFloat(SoundBank.MusicParameter, out _), Is.True);
            Assert.That(_bank.EffectsGroup.audioMixer.GetFloat(SoundBank.EffectsParameter, out _), Is.True);
        }
    }
}
