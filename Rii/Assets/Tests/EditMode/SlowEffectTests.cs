using System;
using NUnit.Framework;
using Rii.Combat;

namespace Rii.Tests
{
    public sealed class SlowEffectTests
    {
        private const float Tolerance = 1e-4f;

        private SlowEffect _slow;

        [SetUp]
        public void SetUp() => _slow = new SlowEffect();

        [Test]
        public void NoEffect_FullSpeed()
        {
            Assert.That(_slow.IsActive, Is.False);
            Assert.That(_slow.Advance(1f), Is.EqualTo(1f));
        }

        [Test]
        public void HalfSpeed_WhileActive()
        {
            _slow.Apply(0.5f, 1.5f);

            Assert.That(_slow.Advance(1f), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(_slow.IsActive, Is.True);
        }

        [Test]
        public void ExpiresMidTick()
        {
            _slow.Apply(0.5f, 1.5f);

            // 1,5 с упівсили й 0,5 с на повній швидкості.
            Assert.That(_slow.Advance(2f), Is.EqualTo(1.25f).Within(Tolerance));
            Assert.That(_slow.IsActive, Is.False);
            Assert.That(_slow.Advance(1f), Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Reapply_RefreshesNotStacks()
        {
            _slow.Apply(0.5f, 1.5f);
            _slow.Advance(1f);
            _slow.Apply(0.5f, 1.5f);

            // Таймер знову 1,5 с, а не 2; сила та сама, а не 75%.
            Assert.That(_slow.Advance(1.5f), Is.EqualTo(0.75f).Within(Tolerance));
            Assert.That(_slow.IsActive, Is.False);
        }

        [Test]
        public void WeakerWhileActive_KeepsStronger()
        {
            _slow.Apply(0.5f, 1f);
            _slow.Apply(0.25f, 1f);

            Assert.That(_slow.Advance(1f), Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void WeakerAfterExpiry_IsWeaker()
        {
            _slow.Apply(0.5f, 1f);
            _slow.Advance(1f);
            _slow.Apply(0.25f, 1f);

            Assert.That(_slow.Advance(1f), Is.EqualTo(0.75f).Within(Tolerance));
        }

        [Test]
        public void SlowOutOfRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _slow.Apply(1.1f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => _slow.Apply(-0.1f, 1f));
        }
    }
}
