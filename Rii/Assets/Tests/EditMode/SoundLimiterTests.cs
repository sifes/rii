using System;
using NUnit.Framework;
using Rii.Audio;

namespace Rii.Tests
{
    public sealed class SoundLimiterTests
    {
        [Test]
        public void SameSound_TooSoon_IsSkipped()
        {
            var limiter = new SoundLimiter(0.06f);

            Assert.That(limiter.TryPlay(SoundId.Laser, 10f), Is.True);
            Assert.That(limiter.TryPlay(SoundId.Laser, 10.05f), Is.False);
            Assert.That(limiter.TryPlay(SoundId.Laser, 10.07f), Is.True, "Пропущений звук не має подовжувати очікування");
        }

        [Test]
        public void DifferentSounds_DoNotBlockEachOther()
        {
            var limiter = new SoundLimiter(0.06f);

            Assert.That(limiter.TryPlay(SoundId.Laser, 1f), Is.True);
            Assert.That(limiter.TryPlay(SoundId.Impulse, 1f), Is.True);
        }

        [Test]
        public void FirstSoundAtZero_Plays() =>
            Assert.That(new SoundLimiter(1f).TryPlay(SoundId.Click, 0f), Is.True);

        [Test]
        public void NegativeInterval_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new SoundLimiter(-0.1f));
    }
}
