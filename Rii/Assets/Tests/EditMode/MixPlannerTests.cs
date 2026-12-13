using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Game.Config;
using Rii.Waves;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rii.Tests
{
    /// <summary>Склад хвиль рівня 1 з числами GDD і затвердженими частками.</summary>
    public sealed class MixPlannerTests
    {
        private Dictionary<EnemyKind, EnemyPrice> _prices;
        private IReadOnlyList<MixShare> _mix;
        private int _bossWave;

        [OneTimeSetUp]
        public void ReadConfigs()
        {
            _prices = new Dictionary<EnemyKind, EnemyPrice>();
            foreach (EnemyKind kind in Enum.GetValues(typeof(EnemyKind)))
            {
                var enemy = EnemyConfig.CreateDefault(kind);
                _prices.Add(kind, enemy.Price);
                Object.DestroyImmediate(enemy);
            }

            var waves = ScriptableObject.CreateInstance<WaveConfig>();
            _mix = waves.Mix;
            _bossWave = waves.BossWave;
            Object.DestroyImmediate(waves);
        }

        private MixPlanner Planner(Difficulty difficulty = Difficulty.Normal) =>
            new MixPlanner(new WaveRules(), new DirectorRules().RangeFor(difficulty).Start, _prices, _mix, _bossWave);

        // Хвиля, Біти, Щити, Стрибуни, групи Рійків, бос.
        [TestCase(1, 10, 0, 0, 0, 0)]
        [TestCase(3, 18, 0, 0, 0, 0)]
        [TestCase(4, 16, 2, 0, 0, 0)]
        [TestCase(5, 15, 2, 4, 0, 0)]
        [TestCase(6, 10, 3, 5, 2, 0)]
        [TestCase(14, 20, 6, 10, 5, 0)]
        [TestCase(15, 10, 2, 4, 2, 1)]
        public void Purchases_FollowShares(int wave, int bits, int shields, int jumpers, int swarms, int bosses)
        {
            var purchases = Planner().Purchases(wave);

            int Count(EnemyKind kind) => purchases.TryGetValue(kind, out var count) ? count : 0;
            Assert.That(Count(EnemyKind.Bit), Is.EqualTo(bits), "Біти");
            Assert.That(Count(EnemyKind.Shield), Is.EqualTo(shields), "Щити");
            Assert.That(Count(EnemyKind.Jumper), Is.EqualTo(jumpers), "Стрибуни");
            Assert.That(Count(EnemyKind.Swarm), Is.EqualTo(swarms), "Групи Рійків");
            Assert.That(Count(EnemyKind.Boss), Is.EqualTo(bosses), "Бос");
        }

        [Test]
        public void EveryWave_FitsBudget_LeavesLessThanOneBit(
            [Values] Difficulty difficulty, [NUnit.Framework.Range(1, 15)] int wave)
        {
            var planner = Planner(difficulty);
            var spent = planner.Purchases(wave).Sum(purchase => purchase.Value * _prices[purchase.Key].Cost);

            Assert.That(planner.BudgetFor(wave) - spent, Is.InRange(0, 9));
        }

        [Test]
        public void Wave4_ShieldsSpread()
        {
            var plan = Planner().Plan(4);
            var shields = Enumerable.Range(0, plan.Count).Where(i => plan[i].Kind == EnemyKind.Shield);

            Assert.That(plan.Count, Is.EqualTo(18));
            Assert.That(shields, Is.EqualTo(new[] { 4, 13 }));
        }

        [Test]
        public void Wave15_BossIsLastAndOnlyOne()
        {
            var plan = Planner().Plan(15);

            Assert.That(plan[plan.Count - 1].Kind, Is.EqualTo(EnemyKind.Boss));
            Assert.That(plan.Count(order => order.Kind == EnemyKind.Boss), Is.EqualTo(1));
        }

        [Test]
        public void SwarmGroup_EightOrders_TightThenPause()
        {
            var plan = Planner().Plan(6);
            var first = Enumerable.Range(0, plan.Count).First(i => plan[i].Kind == EnemyKind.Swarm);
            var group = plan.Skip(first).Take(8).ToArray();

            Assert.That(plan.Count(order => order.Kind == EnemyKind.Swarm), Is.EqualTo(16));
            Assert.That(group.All(order => order.Kind == EnemyKind.Swarm), Is.True);
            Assert.That(group.Take(7).All(order => order.DelayAfter == 0.15f), Is.True);
            Assert.That(group[7].DelayAfter, Is.EqualTo(0.8f));
        }

        [TestCase(Difficulty.Easy, 85, 8)]
        [TestCase(Difficulty.Normal, 100, 10)]
        [TestCase(Difficulty.Hard, 115, 11)]
        public void Difficulty_ScalesBudget(Difficulty difficulty, int budget, int bits)
        {
            Assert.That(Planner(difficulty).BudgetFor(1), Is.EqualTo(budget));
            Assert.That(Planner(difficulty).Plan(1).Count, Is.EqualTo(bits));
        }

        [Test]
        public void SameInput_SamePlan() =>
            Assert.That(Planner().Plan(10).Select(order => order.Kind),
                Is.EqualTo(Planner().Plan(10).Select(order => order.Kind)));

        [Test]
        public void MissingPrice_Throws()
        {
            var planner = new MixPlanner(new WaveRules(), 1f,
                new Dictionary<EnemyKind, EnemyPrice> { [EnemyKind.Bit] = new EnemyPrice(10) }, _mix, _bossWave);

            Assert.That(planner.Plan(1).Count, Is.EqualTo(10));
            Assert.Throws<InvalidOperationException>(() => planner.Plan(4));
        }
    }
}
