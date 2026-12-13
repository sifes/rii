using NUnit.Framework;
using Rii.Game.Config;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class LevelConfigTests
    {
        private LevelConfig _level;

        [SetUp]
        public void SetUp() => _level = ScriptableObject.CreateInstance<LevelConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_level);

        [Test]
        public void Defaults_MatchGddLevel1()
        {
            Assert.That(_level.Width, Is.EqualTo(16));
            Assert.That(_level.Height, Is.EqualTo(9));
            Assert.That(_level.Entrance, Is.EqualTo(new Vector2Int(0, 4)));
            Assert.That(_level.Core, Is.EqualTo(new Vector2Int(15, 4)));
            Assert.That(_level.StartGold, Is.EqualTo(300));
            Assert.That(_level.CoreLives, Is.EqualTo(20));
        }
    }
}
