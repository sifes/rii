using System.Collections;
using NUnit.Framework;
using Rii.Game.Towers;
using Rii.Waves;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Майнер дає золото сам, поки рівень триває (GDD: «Вежі», «Економіка»).</summary>
    public sealed class MinerTests : Level1TestBase
    {
        private static readonly Vector2Int Cell = new Vector2Int(8, 2);

        protected override TowerKind? InitialTower => TowerKind.Miner;

        [Test]
        public void Pays15Every5Seconds_InBuildPhase()
        {
            var miner = PlaceMiner();
            Assert.That(_session.Waves.Phase, Is.EqualTo(WavePhase.Build));
            Assert.That(_session.Wallet.Gold, Is.EqualTo(150));

            miner.Tick(4.9f);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(150));
            Assert.That(miner.IsCoinVisible, Is.False);

            miner.Tick(0.1f);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(165));
            Assert.That(miner.IsCoinVisible, Is.True);

            miner.Tick(5f);
            Assert.That(_session.Wallet.Gold, Is.EqualTo(180));
        }

        [UnityTest]
        public IEnumerator StopsAfterDefeat()
        {
            PlaceMiner();
            Time.timeScale = 20f;
            try
            {
                yield return new WaitForSeconds(6f);
                Assert.That(_session.Wallet.Gold, Is.EqualTo(165), "Майнер мав працювати сам");

                _session.Lives.Lose(20);
                yield return new WaitForSeconds(12f);
                Assert.That(_session.Wallet.Gold, Is.EqualTo(165));
            }
            finally
            {
                Time.timeScale = 1f;
            }
        }

        private MinerTower PlaceMiner()
        {
            Assert.That(_session.TowerBuilder.TryPlace(Cell), Is.True);
            Assert.That(_session.TowerBuilder.TryGetTower(Cell, out var tower), Is.True);
            return (MinerTower)tower;
        }
    }
}
