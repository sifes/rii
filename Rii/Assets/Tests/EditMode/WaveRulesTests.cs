using System;
using System.Linq;
using NUnit.Framework;
using Rii.Game.Config;
using Rii.Waves;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rii.Tests
{
    public sealed class WaveRulesTests
    {
        [Test]
        public void Wave1_Budget100() => Assert.That(new WaveRules().BaseBudgetFor(1), Is.EqualTo(100));

        [Test]
        public void Wave15_Budget660() => Assert.That(new WaveRules().BaseBudgetFor(15), Is.EqualTo(660));

        [Test]
        public void Wave0_Throws() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new WaveRules().BaseBudgetFor(0));

        [Test]
        public void Config_Defaults_MatchGdd()
        {
            var config = ScriptableObject.CreateInstance<WaveConfig>();
            var rules = config.ToRules();
            Object.DestroyImmediate(config);

            Assert.That(rules.TotalWaves, Is.EqualTo(15));
            Assert.That(rules.BuildTime, Is.EqualTo(20f));
            Assert.That(rules.SpawnInterval, Is.EqualTo(0.8f));
            Assert.That(rules.WaveClearBonus, Is.EqualTo(25));
            Assert.That(rules.BaseBudget, Is.EqualTo(100));
            Assert.That(rules.BudgetPerWave, Is.EqualTo(40));
        }
    }

    public sealed class BitsOnlyPlannerTests
    {
        [TestCase(1, 10)]
        [TestCase(2, 14)]
        [TestCase(15, 66)]
        public void Plan_SpendsWholeBudgetOnBits(int wave, int count)
        {
            var plan = new BitsOnlyPlanner(new WaveRules(), 10).Plan(wave);

            Assert.That(plan.Count, Is.EqualTo(count));
            Assert.That(plan.All(kind => kind == EnemyKind.Bit), Is.True);
        }
    }
}
