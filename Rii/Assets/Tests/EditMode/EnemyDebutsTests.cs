using NUnit.Framework;
using Rii.Adaptation;
using Rii.Waves;

namespace Rii.Tests
{
    public sealed class EnemyDebutsTests
    {
        [Test]
        public void EachKind_IsNewOnlyOnce()
        {
            var debuts = new EnemyDebuts();

            Assert.That(debuts.On(1, Wave(EnemyKind.Bit)), Is.EqualTo(new[] { EnemyKind.Bit }));
            Assert.That(debuts.On(2, Wave(EnemyKind.Bit)), Is.Empty);
            Assert.That(debuts.On(3, Wave(EnemyKind.Shield, EnemyKind.Bit, EnemyKind.Jumper)),
                Is.EqualTo(new[] { EnemyKind.Jumper, EnemyKind.Shield }));
            Assert.That(debuts.On(4, Wave(EnemyKind.Shield)), Is.Empty);
        }

        [Test]
        public void SameWave_SameAnswer()
        {
            var debuts = new EnemyDebuts();
            debuts.On(1, Wave(EnemyKind.Bit));

            for (var i = 0; i < 2; i++)
                Assert.That(debuts.On(2, Wave(EnemyKind.Bit, EnemyKind.Shield)), Is.EqualTo(new[] { EnemyKind.Shield }));
        }

        private static WavePurchases Wave(params EnemyKind[] kinds)
        {
            var purchases = new WavePurchases(100);
            foreach (var kind in kinds)
                purchases.Add(kind, 1);
            return purchases;
        }
    }
}
