using NUnit.Framework;
using Rii.Audio;

namespace Rii.Tests
{
    public sealed class VolumeCurveTests
    {
        [TestCase(1f, 0f)]
        [TestCase(0.5f, -6.02f)]
        [TestCase(0.1f, -20f)]
        [TestCase(0.01f, -40f)]
        public void ToDecibels_FollowsAmplitude(float volume, float expected) =>
            Assert.That(VolumeCurve.ToDecibels(volume), Is.EqualTo(expected).Within(0.01f));

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(1e-9f)]
        public void NoVolume_IsSilence(float volume) =>
            Assert.That(VolumeCurve.ToDecibels(volume), Is.EqualTo(VolumeCurve.SilenceDecibels));

        [Test]
        public void AboveOne_IsNotAmplified() => Assert.That(VolumeCurve.ToDecibels(3f), Is.Zero);
    }
}
