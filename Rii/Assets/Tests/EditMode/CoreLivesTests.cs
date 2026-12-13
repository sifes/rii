using System;
using NUnit.Framework;
using Rii.Economy;

namespace Rii.Tests
{
    public sealed class CoreLivesTests
    {
        [Test]
        public void Lose_One()
        {
            var lives = new CoreLives(20);
            var reported = -1;
            lives.Changed += current => reported = current;

            lives.Lose(1);

            Assert.That(lives.Current, Is.EqualTo(19));
            Assert.That(lives.Max, Is.EqualTo(20));
            Assert.That(reported, Is.EqualTo(19));
            Assert.That(lives.IsDepleted, Is.False);
        }

        [Test]
        public void Lose_Five_Boss()
        {
            var lives = new CoreLives(20);

            lives.Lose(5);

            Assert.That(lives.Current, Is.EqualTo(15));
        }

        [Test]
        public void Lose_BelowZero_ClampsAndDepletedOnce()
        {
            var lives = new CoreLives(3);
            var depleted = 0;
            lives.Depleted += () => depleted++;

            lives.Lose(5);
            lives.Lose(1);

            Assert.That(lives.Current, Is.Zero);
            Assert.That(lives.IsDepleted, Is.True);
            Assert.That(depleted, Is.EqualTo(1));
        }

        [Test]
        public void InvalidAmount_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new CoreLives(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new CoreLives(20).Lose(-1));
        }
    }
}
