using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Директор на рівні 1 дістає справжні підсумки хвиль.</summary>
    public sealed class DirectorSceneTests : Level1TestBase
    {
        private Director Director => _session.Director;

        [Test]
        public void StrongDefence_RaisesFactorAfterWave4()
        {
            // Чотири Лазери — 80 шкоди за секунду.
            _session.Wallet.Add(1000);
            foreach (var x in new[] { 5, 6, 7, 8 })
                Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(x, 6)), Is.True);

            for (var i = 0; i < 3; i++)
                PassWave();
            Assert.That(Director.Factor, Is.EqualTo(1f));

            PassWave();

            // Хвиля 4: 16 Бітів і 2 Щити — 660 HP; виходять 13,6 с, тобто M ≈ 1,65.
            Assert.That(Director.Factor, Is.EqualTo(1.1f).Within(1e-4f));
            Assert.That(Director.Mood, Is.EqualTo(SwarmMood.Pressing));
            Assert.That(Director.RewardBonusPercent, Is.EqualTo(10));
        }

        [Test]
        public void ThreeLivesLost_LowersFactor()
        {
            for (var i = 0; i < 3; i++)
                PassWave();

            _session.Waves.StartWaveNow();
            _session.Lives.Lose(3);
            PassWave();

            Assert.That(Director.Factor, Is.EqualTo(0.9f).Within(1e-4f));
            Assert.That(Director.Mood, Is.EqualTo(SwarmMood.Calm));
        }

        [Test]
        public void FullGame_HistoryHas15Waves()
        {
            while (!_session.Waves.IsFinished)
                PassWave();

            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Victory));
            Assert.That(Director.FactorByWave, Has.Count.EqualTo(15));
        }

        [UnityTest]
        public IEnumerator Restart_ForgetsEverything()
        {
            for (var i = 0; i < 3; i++)
                PassWave();
            _session.Waves.StartWaveNow();
            _session.Lives.Lose(3);
            PassWave();
            Assert.That(Director.Counter, Is.Not.Null);

            _session.Restart();
            yield return null;
            yield return null;
            AfterLoad();

            Assert.That(Director.FactorByWave.Single(), Is.EqualTo(1f));
            Assert.That(Director.Counter, Is.Null);
            Assert.That(Director.LastReport, Is.Null);
        }
    }
}
