using System;
using System.Linq;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Waves;

namespace Rii.Tests
{
    /// <summary>Таблиця реакцій Директора з GDD: «Директор: адаптивна складність».</summary>
    public sealed class DirectorTests
    {
        private const float Tolerance = 1e-4f;

        private Director _director;

        [SetUp]
        public void SetUp() => _director = AfterLearning(Difficulty.Normal);

        [Test]
        public void Dominating_RaisesFactorAndReward()
        {
            Play(margin: 2f);

            Assert.That(_director.Factor, Is.EqualTo(1.1f).Within(Tolerance));
            Assert.That(_director.RewardBonusPercent, Is.EqualTo(10));
        }

        [TestCase(1.49f, 1f)]
        [TestCase(1.5f, 1.1f)]
        public void Margin_Threshold(float margin, float factor)
        {
            Play(margin);

            Assert.That(_director.Factor, Is.EqualTo(factor).Within(Tolerance));
        }

        [TestCase(1, 1f)]
        [TestCase(2, 1f)]
        [TestCase(3, 0.9f)]
        [TestCase(7, 0.9f)]
        public void LivesLost_Threshold(int lost, float factor)
        {
            // Великий запас не рятує: важливі втрати.
            Play(margin: 5f, lost: lost);

            Assert.That(_director.Factor, Is.EqualTo(factor).Within(Tolerance));
            Assert.That(_director.RewardBonusPercent, Is.Zero);
        }

        [Test]
        public void Reward_LastsOneWave()
        {
            Play(margin: 2f);
            Play(margin: 1f);

            Assert.That(_director.RewardBonusPercent, Is.Zero);
            Assert.That(_director.Factor, Is.EqualTo(1.1f).Within(Tolerance), "k у рівновазі лишається");
        }

        [Test]
        public void Reward_DoesNotAccumulate()
        {
            Play(margin: 2f);
            Play(margin: 2f);

            Assert.That(_director.RewardBonusPercent, Is.EqualTo(10));
        }

        [TestCase(Difficulty.Easy, 0.85f, 0.7f, 1f)]
        [TestCase(Difficulty.Normal, 1f, 0.85f, 1.2f)]
        [TestCase(Difficulty.Hard, 1.15f, 1f, 1.4f)]
        public void Factor_StaysInRange(Difficulty difficulty, float start, float min, float max)
        {
            _director = AfterLearning(difficulty);
            Assert.That(_director.Factor, Is.EqualTo(start));

            for (var i = 0; i < 15; i++)
                Play(margin: 9f);
            Assert.That(_director.Factor, Is.EqualTo(max));

            for (var i = 0; i < 15; i++)
                Play(margin: 0f, lost: 3);
            Assert.That(_director.Factor, Is.EqualTo(min));
        }

        [TestCase(0)]
        [TestCase(5)]
        public void LearningWaves_OnlyWatch(int lost)
        {
            _director = new Director(new DirectorRules(), Difficulty.Normal);
            for (var wave = 1; wave <= 3; wave++)
            {
                Play(margin: 9f, lost: lost);
                Assert.That(_director.Factor, Is.EqualTo(1f));
                Assert.That(_director.RewardBonusPercent, Is.Zero);
            }

            Play(margin: 9f, lost: lost);
            Assert.That(_director.Factor, Is.Not.EqualTo(1f), "Із 4-ї хвилі Директор уже реагує");
        }

        // Із 20 життів чверть — це 5: менше п'яти забороняє зростання.
        [TestCase(4, 1f)]
        [TestCase(5, 1.1f)]
        public void Mercy_BelowQuarter_NoRaise(int livesLeft, float factor)
        {
            Play(margin: 2f, livesLeft: livesLeft);

            Assert.That(_director.Factor, Is.EqualTo(factor).Within(Tolerance));
        }

        [Test]
        public void Mercy_StillLowersFactor()
        {
            Play(margin: 0f, lost: 3, livesLeft: 2);

            Assert.That(_director.Factor, Is.EqualTo(0.9f).Within(Tolerance));
        }

        [TestCase(0.94f, SwarmMood.Calm)]
        [TestCase(0.95f, SwarmMood.Adapting)]
        [TestCase(1.05f, SwarmMood.Adapting)]
        [TestCase(1.06f, SwarmMood.Pressing)]
        public void Mood_ChangesBeyondFivePercent(float change, SwarmMood mood)
        {
            var range = new FactorRange(1.15f, 0.5f, 2f);
            var isRaise = change > 1f;
            _director = new Director(new DirectorRules(range, range, range, learningWaves: 0,
                raise: isRaise ? change : 1f, lower: isRaise ? 1f : change), Difficulty.Normal);
            Assert.That(_director.Mood, Is.EqualTo(SwarmMood.Adapting));

            Play(margin: 2f, lost: isRaise ? 0 : 3);

            Assert.That(_director.Mood, Is.EqualTo(mood));
        }

        [Test]
        public void FactorByWave_KeepsHistory()
        {
            Play(margin: 2f);
            Play(margin: 0f, lost: 3);

            Assert.That(_director.FactorByWave, Is.EqualTo(new[] { 1f, 1f, 1f, 1f, 1.1f, 0.99f }).Within(Tolerance));
        }

        [Test]
        public void SameReports_SameDecisions()
        {
            var other = AfterLearning(Difficulty.Normal);
            foreach (var margin in new[] { 2f, 0.5f, 1.5f, 3f })
            {
                Play(margin);
                other.Consider(Report(other, margin, 0, 20));
            }

            Assert.That(other.FactorByWave.ToArray(), Is.EqualTo(_director.FactorByWave.ToArray()));
        }

        // Рівно 60% — ще не привід.
        [TestCase(TowerKind.Laser, 0.6f, null)]
        [TestCase(TowerKind.Laser, 0.61f, EnemyKind.Shield)]
        [TestCase(TowerKind.Impulse, 0.61f, EnemyKind.Jumper)]
        [TestCase(TowerKind.Impulse, 1f, EnemyKind.Jumper)]
        public void Counter_WhenOneTowerDealsOver60Percent(TowerKind tower, float share, EnemyKind? counter)
        {
            PlayWithTower(tower, share);

            Assert.That(_director.Counter, Is.EqualTo(counter));
            Assert.That(_director.Demand.Counter, Is.EqualTo(counter));
            Assert.That(_director.Demand.CounterPercent, Is.EqualTo(30));
        }

        [Test]
        public void Counter_FirstAnswersWave3()
        {
            _director = new Director(new DirectorRules(), Difficulty.Normal);

            PlayWithTower(TowerKind.Laser, 1f);
            Assert.That(_director.Counter, Is.Null);
            PlayWithTower(TowerKind.Laser, 1f);
            Assert.That(_director.Counter, Is.Null);
            PlayWithTower(TowerKind.Laser, 1f);
            Assert.That(_director.Counter, Is.EqualTo(EnemyKind.Shield));
            Assert.That(_director.Factor, Is.EqualTo(1f), "k після хвилі 3 ще не змінюється");
        }

        [Test]
        public void Counter_LastsOneWave()
        {
            PlayWithTower(TowerKind.Laser, 0.9f);
            PlayWithTower(TowerKind.Laser, 0.5f);

            Assert.That(_director.Counter, Is.Null);
        }

        [Test]
        public void NoDamage_NoCounter()
        {
            Play(margin: 0f, lost: 5);

            Assert.That(_director.Counter, Is.Null);
        }

        [Test]
        public void WrongWave_Throws() =>
            Assert.Throws<InvalidOperationException>(() => _director.Consider(new WaveReport { Wave = 9, MaxLives = 20 }));

        [Test]
        public void Margin_IsDamageOverHealth()
        {
            var report = new WaveReport { TowerDps = 40f, Duration = 15f, WaveHealth = 300f };

            Assert.That(report.Margin, Is.EqualTo(2f));
            Assert.That(new WaveReport { TowerDps = 40f, Duration = 15f }.Margin, Is.Zero);
        }

        private static Director AfterLearning(Difficulty difficulty)
        {
            var director = new Director(new DirectorRules(), difficulty);
            for (var i = 0; i < 3; i++)
                director.Consider(Report(director, 1f, 0, 20));
            return director;
        }

        private void Play(float margin, int lost = 0, int livesLeft = 20) =>
            _director.Consider(Report(_director, margin, lost, livesLeft));

        private void PlayWithTower(TowerKind tower, float share)
        {
            var report = Report(_director, 1f, 0, 20);
            report.MainTower = tower;
            report.MainTowerShare = share;
            _director.Consider(report);
        }

        private static WaveReport Report(Director director, float margin, int lost, int livesLeft) => new WaveReport
        {
            Wave = director.FactorByWave.Count,
            LivesLost = lost,
            LivesLeft = livesLeft,
            MaxLives = 20,
            TowerDps = margin,
            Duration = 1f,
            WaveHealth = 1f,
        };
    }
}
