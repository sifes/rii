using System;
using NUnit.Framework;
using Rii.Grid;
using Rii.Navigation;
using UnityEngine;

namespace Rii.Tests.EditMode
{
    public sealed class DangerMapTests
    {
        private static readonly Vector2Int A = new Vector2Int(5, 4);
        private static readonly Vector2Int B = new Vector2Int(8, 4);

        private DangerMap _danger;

        [SetUp]
        public void CreateMap() =>
            _danger = new DangerMap(new GridMap(16, 9, new Vector2Int(0, 4), new Vector2Int(15, 4)));

        [Test]
        public void WorstCell_Is100_OthersProportional()
        {
            _danger.Record(A, 30f);
            _danger.Record(A, 10f);
            _danger.Record(B, 10f);
            _danger.EndWave();

            Assert.That(_danger.DangerAt(A), Is.EqualTo(100f).Within(1e-3f));
            Assert.That(_danger.DangerAt(B), Is.EqualTo(25f).Within(1e-3f));
            Assert.That(_danger.DangerAt(new Vector2Int(0, 0)), Is.Zero);
        }

        [Test]
        public void OldWave_WeighsHalf()
        {
            _danger.Record(A, 100f);
            _danger.EndWave();
            _danger.Record(B, 100f);
            _danger.EndWave();

            Assert.That(_danger.DangerAt(A), Is.EqualTo(50f).Within(1e-3f));
            Assert.That(_danger.DangerAt(B), Is.EqualTo(100f).Within(1e-3f));
        }

        [Test]
        public void DuringWave_Unchanged()
        {
            _danger.Record(A, 100f);
            _danger.EndWave();

            _danger.Record(B, 5000f);

            Assert.That(_danger.DangerAt(A), Is.EqualTo(100f).Within(1e-3f));
            Assert.That(_danger.DangerAt(B), Is.Zero);
        }

        [Test]
        public void NoDamage_AllZero()
        {
            _danger.EndWave();

            Assert.That(_danger.DangerAt(A), Is.Zero);
            Assert.That(_danger.StepCost(A, 1f), Is.EqualTo(10f));
        }

        // Найгірша клітинка: Біт і Рійок, Щит, Стрибун і бос.
        [TestCase(1f, 110f)]
        [TestCase(0.3f, 40f)]
        [TestCase(0f, 10f)]
        public void Cost_UsesCaution(float caution, float expected)
        {
            _danger.Record(A, 7f);
            _danger.EndWave();

            Assert.That(_danger.StepCost(A, caution), Is.EqualTo(expected).Within(1e-3f));
        }

        [Test]
        public void WrongInput_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _danger.Record(A, -1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => _danger.Record(new Vector2Int(16, 0), 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => _danger.DangerAt(new Vector2Int(0, -1)));
        }
    }
}
