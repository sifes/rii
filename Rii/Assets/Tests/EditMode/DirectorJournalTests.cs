using System;
using System.Linq;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Waves;

namespace Rii.Tests
{
    public sealed class DirectorJournalTests
    {
        private Director _director;
        private DirectorJournal _journal;

        [SetUp]
        public void SetUp()
        {
            _director = new Director(new DirectorRules(), Difficulty.Normal);
            _journal = new DirectorJournal();
        }

        [Test]
        public void Entry_KeepsWhatDirectorSawAndDecided()
        {
            for (var wave = 1; wave <= 3; wave++)
                Play(margin: 1f);
            Play(margin: 2f, counters: 2);

            var entry = _journal.Entries.Last();
            Assert.That(entry.Wave, Is.EqualTo(4));
            Assert.That(entry.Margin, Is.EqualTo(2f).Within(1e-4f));
            Assert.That(entry.LivesLost, Is.Zero);
            Assert.That(entry.FactorBefore, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(entry.Factor, Is.EqualTo(1.1f).Within(1e-4f));
            Assert.That(entry.Mood, Is.EqualTo(SwarmMood.Pressing));
            Assert.That(entry.RewardBonusPercent, Is.EqualTo(10));
            Assert.That(entry.Counter, Is.EqualTo("+2 Щити"));
        }

        [Test]
        public void Counter_WithoutPurchases_IsEmpty()
        {
            for (var wave = 1; wave <= 3; wave++)
                Play(margin: 1f);
            Assert.That(_director.Counter, Is.Not.Null);
            Assert.That(_journal.Entries.Last().Counter, Is.Null);
        }

        [Test]
        public void Latest_GivesLastEntriesInOrder()
        {
            Assert.That(_journal.Latest(5), Is.Empty);
            for (var wave = 1; wave <= 7; wave++)
                Play(margin: 1f);

            Assert.That(_journal.Latest(5).Select(entry => entry.Wave), Is.EqualTo(new[] { 3, 4, 5, 6, 7 }));
        }

        [Test]
        public void Added_IsRaised()
        {
            var waves = 0;
            _journal.Added += entry => waves = entry.Wave;
            Play(margin: 1f);
            Assert.That(waves, Is.EqualTo(1));
        }

        [Test]
        public void BeforeFirstWave_Throws() =>
            Assert.Throws<InvalidOperationException>(() => _journal.Record(_director, new WavePurchases(100)));

        private void Play(float margin, int counters = 0)
        {
            _director.Consider(new WaveReport
            {
                Wave = _director.FactorByWave.Count,
                LivesLeft = 20,
                MaxLives = 20,
                TowerDps = margin,
                Duration = 1f,
                WaveHealth = 1f,
                MainTower = TowerKind.Laser,
                MainTowerShare = 0.9f,
            });
            var next = new WavePurchases(100);
            if (counters > 0)
                next.AddCounter(EnemyKind.Shield, counters);
            _journal.Record(_director, next);
        }
    }
}
