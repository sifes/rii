using System;
using NUnit.Framework;
using Rii.Combat;

namespace Rii.Tests
{
    public sealed class HealthTests
    {
        [Test]
        public void Bit_DiesAfterThreeLaserHits()
        {
            var health = new Health(30f);

            health.TakeDamage(10f);
            health.TakeDamage(10f);
            Assert.That(health.IsDead, Is.False);

            health.TakeDamage(10f);
            Assert.That(health.IsDead, Is.True);
        }

        [Test]
        public void TakeDamage_AfterDeath_Zero()
        {
            var health = new Health(30f);
            health.TakeDamage(30f);

            Assert.That(health.TakeDamage(10f), Is.Zero);
            Assert.That(health.Current, Is.Zero);
        }

        [Test]
        public void Overkill_ReturnsRemainingAndClampsToZero()
        {
            var health = new Health(30f);
            health.TakeDamage(25f);

            Assert.That(health.TakeDamage(10f), Is.EqualTo(5f));
            Assert.That(health.Current, Is.Zero);
        }

        [Test]
        public void InvalidInput_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(30f).TakeDamage(-1f));
        }
    }
}
