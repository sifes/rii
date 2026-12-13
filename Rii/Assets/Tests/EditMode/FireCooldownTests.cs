using System;
using NUnit.Framework;
using Rii.Combat;

namespace Rii.Tests
{
    public sealed class FireCooldownTests
    {
        [Test]
        public void StartsReady() => Assert.That(new FireCooldown(2f).IsReady, Is.True);

        [Test]
        public void TwoPerSecond_ReadyEveryHalfSecond()
        {
            var cooldown = new FireCooldown(2f);

            for (var shot = 0; shot < 3; shot++)
            {
                cooldown.Consume();
                cooldown.Tick(0.4f);
                Assert.That(cooldown.IsReady, Is.False);
                cooldown.Tick(0.1f);
                Assert.That(cooldown.IsReady, Is.True);
            }
        }

        [Test]
        public void Consume_NotReadyUntilInterval()
        {
            var cooldown = new FireCooldown(2f);
            cooldown.Consume();

            Assert.That(cooldown.IsReady, Is.False);
            Assert.Throws<InvalidOperationException>(() => cooldown.Consume());
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(144)]
        public void Rate_DoesNotDependOnFrameRate(int fps)
        {
            var cooldown = new FireCooldown(2f);
            var shots = 0;

            for (var frame = 0; frame < fps * 10; frame++)
            {
                if (cooldown.IsReady)
                {
                    cooldown.Consume();
                    shots++;
                }
                cooldown.Tick(1f / fps);
            }

            Assert.That(shots, Is.EqualTo(20));
        }

        [Test]
        public void LongIdle_DoesNotStoreShots()
        {
            var cooldown = new FireCooldown(2f);
            for (var i = 0; i < 600; i++)
                cooldown.Tick(1f / 60f);

            cooldown.Consume();

            Assert.That(cooldown.IsReady, Is.False);
        }
    }
}
