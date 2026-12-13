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
            Planner(new WaveDemand(new DirectorRules().RangeFor(difficulty).Start));

        private MixPlanner Planner(WaveDemand demand) =>
            new MixPlanner(new WaveRules(), () => demand, _prices, _mix, _bossWave);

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

            AssertCounts(purchases, bits, shields, jumpers, swarms, bosses);
            Assert.That(purchases.CounterCount, Is.Zero);
        }

        // Хвиля, k, контрпік, Біти, Щити, Стрибуни, групи Рійків, бос, додано контрпіком.
        [TestCase(4, 1f, EnemyKind.Shield, 10, 4, 0, 0, 0, 2)]
        [TestCase(4, 1f, EnemyKind.Jumper, 10, 2, 5, 0, 0, 5)]
        [TestCase(7, 1f, EnemyKind.Shield, 5, 6, 5, 2, 0, 3)]
        [TestCase(7, 1f, EnemyKind.Jumper, 4, 3, 13, 2, 0, 8)]
        [TestCase(7, 1.2f, EnemyKind.Shield, 2, 8, 6, 3, 0, 4)]
        [TestCase(15, 1f, EnemyKind.Shield, 4, 4, 4, 2, 1, 2)]
        [TestCase(15, 0.7f, EnemyKind.Shield, 5, 0, 1, 0, 1, 0)]
        public void Counter_ReplacesBits(int wave, float factor, EnemyKind counter,
            int bits, int shields, int jumpers, int swarms, int bosses, int added)
        {
            var purchases = Planner(new WaveDemand(factor, counter, 30)).Purchases(wave);

            AssertCounts(purchases, bits, shields, jumpers, swarms, bosses);
            Assert.That(purchases.CounterCount, Is.EqualTo(added));
        }

        [Test]
        public void Counter_NeverExceedsBudget(
            [Values(EnemyKind.Shield, EnemyKind.Jumper)] EnemyKind counter,
            [Values(0.7f, 1f, 1.4f)] float factor, [NUnit.Framework.Range(4, 15)] int wave)
        {
            var purchases = Planner(new WaveDemand(factor, counter, 30)).Purchases(wave);

            Assert.That(purchases.Budget - CostOf(purchases), Is.InRange(0, 9));
        }

        [Test]
        public void CounterBiggerThanBitsShare_TakesOnlyWhatIsLeft()
        {
            var purchases = Planner(new WaveDemand(1f, EnemyKind.Shield, 100)).Purchases(7);

            Assert.That(purchases.Budget - CostOf(purchases), Is.InRange(0, 9));
            Assert.That(purchases.CountOf(EnemyKind.Swarm), Is.EqualTo(2));
        }

        [Test]
        public void Demand_IsReadForEveryWave()
        {
            var demand = new WaveDemand(1f);
            var planner = new MixPlanner(new WaveRules(), () => demand, _prices, _mix, _bossWave);
            Assert.That(planner.Purchases(4).Budget, Is.EqualTo(220));

            demand = new WaveDemand(0.9f);
            Assert.That(planner.Purchases(5).Budget, Is.EqualTo(234));
        }

        private int CostOf(WavePurchases purchases) =>
            purchases.Counts.Sum(purchase => purchase.Value * _prices[purchase.Key].Cost);

        private static void AssertCounts(WavePurchases purchases, int bits, int shields, int jumpers, int swarms, int bosses)
        {
            Assert.That(purchases.CountOf(EnemyKind.Bit), Is.EqualTo(bits), "Біти");
            Assert.That(purchases.CountOf(EnemyKind.Shield), Is.EqualTo(shields), "Щити");
            Assert.That(purchases.CountOf(EnemyKind.Jumper), Is.EqualTo(jumpers), "Стрибуни");
            Assert.That(purchases.CountOf(EnemyKind.Swarm), Is.EqualTo(swarms), "Групи Рійків");
            Assert.That(purchases.CountOf(EnemyKind.Boss), Is.EqualTo(bosses), "Бос");
        }

        [Test]
        public void EveryWave_FitsBudget_LeavesLessThanOneBit(
            [Values] Difficulty difficulty, [NUnit.Framework.Range(1, 15)] int wave)
        {
            var purchases = Planner(difficulty).Purchases(wave);

            Assert.That(purchases.Budget - CostOf(purchases), Is.InRange(0, 9));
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
            Assert.That(Planner(difficulty).Purchases(1).Budget, Is.EqualTo(budget));
            Assert.That(Planner(difficulty).Plan(1).Count, Is.EqualTo(bits));
        }

        [Test]
        public void SameInput_SamePlan() =>
            Assert.That(Planner().Plan(10).Select(order => order.Kind),
                Is.EqualTo(Planner().Plan(10).Select(order => order.Kind)));

        [Test]
        public void MissingPrice_Throws()
        {
            var planner = new MixPlanner(new WaveRules(), () => new WaveDemand(1f),
                new Dictionary<EnemyKind, EnemyPrice> { [EnemyKind.Bit] = new EnemyPrice(10) }, _mix, _bossWave);

            Assert.That(planner.Plan(1).Count, Is.EqualTo(10));
            Assert.Throws<InvalidOperationException>(() => planner.Plan(4));
        }
    }
}
