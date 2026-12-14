using System;
using NUnit.Framework;
using Rii.Economy;

namespace Rii.Tests
{
    public sealed class TowerLevelTests
    {
        private static readonly UpgradeRules Gdd = new UpgradeRules(40, 75, 100, 70);

        // Ціна вежі, ціни рівнів 2 і 3, повернення на рівнях 1–3.
        [TestCase(100, 75, 100, 70, 122, 192)]
        [TestCase(120, 90, 120, 84, 147, 231)]
        [TestCase(150, 112, 150, 105, 183, 288)]
        public void PricesAndRefunds_MatchGdd(int price, int second, int third, int refund1, int refund2, int refund3)
        {
            var level = new TowerLevel(price, Gdd);
            Assert.That(level.UpgradeCost, Is.EqualTo(second));
            Assert.That(level.Refund, Is.EqualTo(refund1));

            level.Upgrade();
            Assert.That(level.Current, Is.EqualTo(2));
            Assert.That(level.UpgradeCost, Is.EqualTo(third));
            Assert.That(level.Refund, Is.EqualTo(refund2));

            level.Upgrade();
            Assert.That(level.Current, Is.EqualTo(3));
            Assert.That(level.Invested, Is.EqualTo(price + second + third));
            Assert.That(level.Refund, Is.EqualTo(refund3));
        }

        [Test]
        public void ThirdLevel_IsLast()
        {
            var level = new TowerLevel(100, Gdd);
            level.Upgrade();
            Assert.That(level.IsMax, Is.False);
            level.Upgrade();

            Assert.That(level.IsMax, Is.True);
            Assert.That(level.UpgradeCost, Is.Zero);
            Assert.Throws<InvalidOperationException>(level.Upgrade);
        }

        [Test]
        public void NegativeNumbers_Throw()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new TowerLevel(-1, Gdd));
            Assert.Throws<ArgumentOutOfRangeException>(() => new UpgradeRules(40, 75, 100, -1));
        }
    }
}
