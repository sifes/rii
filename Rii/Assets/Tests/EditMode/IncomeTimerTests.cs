using System;
using NUnit.Framework;
using Rii.Economy;

namespace Rii.Tests
{
    public sealed class IncomeTimerTests
    {
        [Test]
        public void FirstPayoutAfterInterval()
        {
            var timer = new IncomeTimer(5f);

            Assert.That(timer.Tick(4.9f), Is.Zero);
            Assert.That(timer.Tick(0.1f), Is.EqualTo(1));
            Assert.That(timer.Tick(0.1f), Is.Zero);
        }

        [Test]
        public void LongTick_PaysSeveral_AndKeepsRemainder()
        {
            var timer = new IncomeTimer(5f);

            Assert.That(timer.Tick(12f), Is.EqualTo(2));
            Assert.That(timer.Tick(3f), Is.EqualTo(1));
        }

        [Test]
        public void SmallSteps_NoDrift()
        {
            var timer = new IncomeTimer(5f);
            var payouts = 0;
            for (var i = 0; i < 60 * 50; i++)
                payouts += timer.Tick(1f / 60f);

            Assert.That(payouts, Is.EqualTo(10));
        }

        [Test]
        public void ZeroInterval_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new IncomeTimer(0f));
    }
}
