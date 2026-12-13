using System;
using NUnit.Framework;
using Rii.Adaptation;

namespace Rii.Tests
{
    public sealed class FactorAxesTests
    {
        private static readonly FactorRange Normal = new FactorRange(1f, 0.85f, 1.2f);

        [TestCase(1, 0f)]
        [TestCase(8, 0.5f)]
        [TestCase(15, 1f)]
        public void Waves_SpreadEvenly(int wave, float expected) =>
            Assert.That(new FactorAxes(Normal, 15).X(wave), Is.EqualTo(expected).Within(1e-5f));

        [TestCase(0.85f, 0f)]
        [TestCase(1.025f, 0.5f)]
        [TestCase(1.2f, 1f)]
        [TestCase(0.5f, 0f)]
        [TestCase(2f, 1f)]
        public void Factor_IsMeasuredBetweenLimits(float factor, float expected) =>
            Assert.That(new FactorAxes(Normal, 15).Y(factor), Is.EqualTo(expected).Within(1e-5f));

        [TestCase(1, new[] { 1 })]
        [TestCase(4, new[] { 1, 4 })]
        [TestCase(6, new[] { 1, 6 })]
        [TestCase(15, new[] { 1, 5, 10, 15 })]
        [TestCase(18, new[] { 1, 5, 10, 15, 18 })]
        public void Ticks_FirstEveryFifthAndLast(int total, int[] expected) =>
            Assert.That(new FactorAxes(Normal, total).Ticks, Is.EqualTo(expected));

        [Test]
        public void Levels_WithoutRepeats()
        {
            Assert.That(new FactorAxes(Normal, 15).Levels, Is.EqualTo(new[] { 1.2f, 1f, 0.85f }));
            Assert.That(new FactorAxes(new FactorRange(1f, 1f, 1.4f), 15).Levels, Is.EqualTo(new[] { 1.4f, 1f }));
        }

        [Test]
        public void SingleWaveAndFixedFactor_DoNotDivideByZero()
        {
            var axes = new FactorAxes(new FactorRange(1f, 1f, 1f), 1);

            Assert.That(axes.X(1), Is.Zero);
            Assert.That(axes.Y(1f), Is.EqualTo(0.5f));
        }

        [TestCase(0)]
        [TestCase(16)]
        public void WaveOutsideLevel_Throws(int wave) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new FactorAxes(Normal, 15).X(wave));
    }
}
