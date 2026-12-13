using System.Collections.Generic;
using NUnit.Framework;
using Rii.Session;
using Rii.Waves;

namespace Rii.Tests
{
    public sealed class GameSettingsTests
    {
        private MemoryStore _store;
        private GameSettings _settings;

        [SetUp]
        public void SetUp()
        {
            _store = new MemoryStore();
            _settings = new GameSettings(_store);
        }

        [Test]
        public void Defaults()
        {
            Assert.That(_settings.MusicVolume, Is.EqualTo(0.7f));
            Assert.That(_settings.EffectsVolume, Is.EqualTo(0.7f));
            Assert.That(_settings.Difficulty, Is.EqualTo(Difficulty.Normal));
        }

        [Test]
        public void SavedValues_AreReadBack()
        {
            _settings.MusicVolume = 0.25f;
            _settings.EffectsVolume = 0f;
            _settings.Difficulty = Difficulty.Hard;

            var reopened = new GameSettings(_store);
            Assert.That(reopened.MusicVolume, Is.EqualTo(0.25f));
            Assert.That(reopened.EffectsVolume, Is.Zero);
            Assert.That(reopened.Difficulty, Is.EqualTo(Difficulty.Hard));
        }

        [TestCase(-0.5f, 0f)]
        [TestCase(1.5f, 1f)]
        public void Volume_ClampedTo01(float value, float expected)
        {
            _settings.MusicVolume = value;
            _settings.EffectsVolume = value;

            Assert.That(_settings.MusicVolume, Is.EqualTo(expected));
            Assert.That(_settings.EffectsVolume, Is.EqualTo(expected));
        }

        [Test]
        public void BrokenSavedVolume_ClampedOnRead()
        {
            _settings.MusicVolume = 0.5f;
            _store.SetAllFloats(7f);

            Assert.That(_settings.MusicVolume, Is.EqualTo(1f));
        }

        [TestCase(-1)]
        [TestCase(99)]
        public void UnknownDifficulty_FallsBackToNormal(int saved)
        {
            _settings.Difficulty = (Difficulty)saved;

            Assert.That(_settings.Difficulty, Is.EqualTo(Difficulty.Normal));
        }

        private sealed class MemoryStore : ISettingsStore
        {
            private readonly Dictionary<string, float> _floats = new Dictionary<string, float>();
            private readonly Dictionary<string, int> _ints = new Dictionary<string, int>();

            public float GetFloat(string key, float fallback) => _floats.TryGetValue(key, out var value) ? value : fallback;
            public void SetFloat(string key, float value) => _floats[key] = value;
            public int GetInt(string key, int fallback) => _ints.TryGetValue(key, out var value) ? value : fallback;
            public void SetInt(string key, int value) => _ints[key] = value;

            public void SetAllFloats(float value)
            {
                foreach (var key in new List<string>(_floats.Keys))
                    _floats[key] = value;
            }
        }
    }
}
