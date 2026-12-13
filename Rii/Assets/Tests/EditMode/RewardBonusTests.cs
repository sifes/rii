using System;
using System.Linq;
using NUnit.Framework;
using Rii.Economy;

namespace Rii.Tests
{
    public sealed class RewardBonusTests
    {
        [Test]
        public void TenBits_Give55()
        {
            var bonus = new RewardBonus { Percent = 10 };

            Assert.That(Enumerable.Range(0, 10).Sum(_ => bonus.Apply(5)), Is.EqualTo(55));
        }

        [Test]
        public void EnemyNeverPaysLessThanUsual()
        {
            var bonus = new RewardBonus { Percent = 10 };

            Assert.That(bonus.Apply(5), Is.EqualTo(5));
            Assert.That(bonus.Apply(5), Is.EqualTo(6));
            Assert.That(bonus.Apply(100), Is.EqualTo(110));
        }

        [Test]
        public void Off_GivesBase()
        {
            var bonus = new RewardBonus { Percent = 10 };
            bonus.Apply(9);
            bonus.Percent = 0;

            Assert.That(Enumerable.Range(0, 10).Sum(_ => bonus.Apply(5)), Is.EqualTo(50));
        }

        [Test]
        public void WrongInput_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new RewardBonus { Percent = -1 });
            Assert.Throws<ArgumentOutOfRangeException>(() => new RewardBonus().Apply(-1));
        }
    }
}
