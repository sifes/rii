using System;
using NUnit.Framework;
using Rii.Economy;

namespace Rii.Tests
{
    public sealed class StarRatingTests
    {
        [TestCase(0, 0)]
        [TestCase(1, 1)]
        [TestCase(9, 1)]
        [TestCase(10, 2)]
        [TestCase(19, 2)]
        [TestCase(20, 3)]
        public void Of20Lives(int lives, int stars) => Assert.That(StarRating.For(lives, 20), Is.EqualTo(stars));

        // Половина від 5 — 2,5 життя.
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        public void OddMax_HalfIsNotRoundedDown(int lives, int stars) =>
            Assert.That(StarRating.For(lives, 5), Is.EqualTo(stars));

        [Test]
        public void ImpossibleLives_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => StarRating.For(-1, 20));
            Assert.Throws<ArgumentOutOfRangeException>(() => StarRating.For(21, 20));
            Assert.Throws<ArgumentOutOfRangeException>(() => StarRating.For(0, 0));
        }
    }
}
