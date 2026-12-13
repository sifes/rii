using NUnit.Framework;
using Rii.Adaptation;
using Rii.Game.Config;
using Rii.Waves;
using UnityEngine;

namespace Rii.Tests
{
    public sealed class DirectorConfigTests
    {
        [Test]
        public void NewConfig_MatchesGdd()
        {
            var config = ScriptableObject.CreateInstance<DirectorConfig>();
            try
            {
                AssertGdd(config.ToRules());
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void RulesWithoutConfig_MatchGdd() => AssertGdd(new DirectorRules());

        private static void AssertGdd(DirectorRules rules)
        {
            AssertRange(rules.RangeFor(Difficulty.Easy), 0.85f, 0.7f, 1f);
            AssertRange(rules.RangeFor(Difficulty.Normal), 1f, 0.85f, 1.2f);
            AssertRange(rules.RangeFor(Difficulty.Hard), 1.15f, 1f, 1.4f);
            Assert.That(rules.LearningWaves, Is.EqualTo(3));
            Assert.That(rules.DominatingMargin, Is.EqualTo(1.5f));
            Assert.That(rules.Raise, Is.EqualTo(1.1f));
            Assert.That(rules.RewardBonusPercent, Is.EqualTo(10));
            Assert.That(rules.StrugglingLives, Is.EqualTo(3));
            Assert.That(rules.Lower, Is.EqualTo(0.9f));
            Assert.That(rules.MercyPercent, Is.EqualTo(25));
            Assert.That(rules.MoodPercent, Is.EqualTo(5));
            Assert.That(rules.Counter.DamagePercent, Is.EqualTo(60));
            Assert.That(rules.Counter.BudgetPercent, Is.EqualTo(30));
            Assert.That(rules.Counter.AnswerTo(TowerKind.Laser), Is.EqualTo(EnemyKind.Shield));
            Assert.That(rules.Counter.AnswerTo(TowerKind.Impulse), Is.EqualTo(EnemyKind.Jumper));
            Assert.That(rules.Counter.AnswerTo(TowerKind.Lag), Is.Null);
        }

        private static void AssertRange(FactorRange range, float start, float min, float max) =>
            Assert.That(new[] { range.Start, range.Min, range.Max }, Is.EqualTo(new[] { start, min, max }));
    }
}
