using NUnit.Framework;
using Rii.Game.Config;
using Rii.Waves;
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

        [TestCase(Difficulty.Easy, 500)]
        [TestCase(Difficulty.Normal, 350)]
        [TestCase(Difficulty.Hard, 300)]
        public void StartGold_DependsOnDifficulty(Difficulty difficulty, int gold) =>
            Assert.That(_level.StartGoldFor(difficulty), Is.EqualTo(gold));

        [Test]
        public void Defaults_MatchGddLevel1()
        {
            Assert.That(_level.Width, Is.EqualTo(16));
            Assert.That(_level.Height, Is.EqualTo(9));
            Assert.That(_level.Entrance, Is.EqualTo(new Vector2Int(0, 4)));
            Assert.That(_level.Core, Is.EqualTo(new Vector2Int(15, 4)));
            Assert.That(_level.CoreLives, Is.EqualTo(20));
        }
    }
}
