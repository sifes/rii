using System;
using NUnit.Framework;
using Rii.Economy;

namespace Rii.Tests.EditMode
{
    public sealed class WalletTests
    {
        [Test]
        public void New_HasStartGold() => Assert.That(new Wallet(300).Gold, Is.EqualTo(300));

        [Test]
        public void TrySpend_ExactAmount_SucceedsToZero()
        {
            var wallet = new Wallet(100);

            Assert.That(wallet.TrySpend(100), Is.True);
            Assert.That(wallet.Gold, Is.Zero);
        }

        [Test]
        public void TrySpend_NotEnough_FalseAndUnchanged()
        {
            var wallet = new Wallet(99);
            var raised = false;
            wallet.Changed += _ => raised = true;

            Assert.That(wallet.TrySpend(100), Is.False);
            Assert.That(wallet.Gold, Is.EqualTo(99));
            Assert.That(raised, Is.False);
        }

        [Test]
        public void Add_RaisesChanged()
        {
            var wallet = new Wallet(300);
            var reported = -1;
            wallet.Changed += gold => reported = gold;

            wallet.Add(25);

            Assert.That(reported, Is.EqualTo(325));
        }

        [Test]
        public void TrySpend_RaisesChanged()
        {
            var wallet = new Wallet(300);
            var reported = -1;
            wallet.Changed += gold => reported = gold;

            wallet.TrySpend(100);

            Assert.That(reported, Is.EqualTo(200));
        }

        [Test]
        public void CanAfford_ComparesWithGold()
        {
            var wallet = new Wallet(100);

            Assert.That(wallet.CanAfford(100), Is.True);
            Assert.That(wallet.CanAfford(101), Is.False);
        }

        [Test]
        public void Totals_ExcludeStartGold()
        {
            var wallet = new Wallet(300);
            wallet.Add(25);
            wallet.Add(10);
            wallet.TrySpend(100);
            wallet.TrySpend(1000);

            Assert.That(wallet.TotalEarned, Is.EqualTo(35));
            Assert.That(wallet.TotalSpent, Is.EqualTo(100), "Невдала покупка не рахується");
        }

        [Test]
        public void Refund_ReturnsGold_LowersSpent_IsNotEarned()
        {
            var wallet = new Wallet(300);
            wallet.TrySpend(100);
            var reported = 0;
            wallet.Changed += gold => reported = gold;

            wallet.Refund(70);

            Assert.That(wallet.Gold, Is.EqualTo(270));
            Assert.That(reported, Is.EqualTo(270));
            Assert.That(wallet.TotalEarned, Is.Zero);
            Assert.That(wallet.TotalSpent, Is.EqualTo(30));
        }

        [Test]
        public void NegativeAmount_Throws()
        {
            var wallet = new Wallet(100);

            Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Add(-5));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Refund(-5));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(-5));
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.CanAfford(-5));
        }
    }
}
