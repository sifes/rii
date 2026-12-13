using System;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Navigation;
using Rii.Waves;

namespace Rii.Tests
{
    /// <summary>Тексти панелі намірів із затвердженого макета етапу 3.</summary>
    public sealed class IntentTextTests
    {
        private static readonly EnemyKind[] NoDebuts = Array.Empty<EnemyKind>();

        private Director _director;

        [SetUp]
        public void SetUp() => _director = new Director(new DirectorRules(), Difficulty.Normal);

        [Test]
        public void Learning_SaysWatching()
        {
            var intent = Intent(Wave((EnemyKind.Bit, 10)), EnemyKind.Bit);

            Assert.That(intent.Mood, Is.EqualTo(SwarmMood.Adapting));
            Assert.That(intent.Observation, Is.EqualTo("Поки нічого, придивляється"));
            Assert.That(intent.Wave, Is.EqualTo("Лише Біти"));
            Assert.That(intent.Route, Is.EqualTo("Найкоротший шлях"));
            Assert.That(intent.Reward, Is.Empty);
        }

        [TestCase(TowerKind.Laser, 0.64f, "64% шкоди — від\u00A0Лазерів", "+4 Щити")]
        [TestCase(TowerKind.Impulse, 0.72f, "72% шкоди — від\u00A0Імпульсів", "+4 Стрибуни")]
        [TestCase(TowerKind.Laser, 1f, "100% шкоди — від\u00A0Лазерів", "+4 Щити")]
        public void Counter_NamesTowerAndEnemy(TowerKind tower, float share, string observation, string wave)
        {
            Learn();
            Consider(tower: tower, share: share);

            var intent = Intent(WithCounter(Wave((EnemyKind.Bit, 10)), 4));

            Assert.That(intent.Observation, Is.EqualTo(observation));
            Assert.That(intent.Wave, Is.EqualTo(wave));
        }

        [Test]
        public void CounterWithoutPurchases_NotPromised()
        {
            Learn();
            Consider(tower: TowerKind.Laser, share: 0.9f);

            var intent = Intent(WithCounter(Wave((EnemyKind.Bit, 10), (EnemyKind.Shield, 2)), 0));

            Assert.That(intent.Wave, Is.EqualTo("Звичайний склад"));
        }

        [Test]
        public void Share_NotOverThreshold_IsNotMentioned()
        {
            Consider(tower: TowerKind.Laser, share: 0.6f);

            Assert.That(Intent(Wave((EnemyKind.Bit, 10))).Observation, Is.EqualTo("Оборона тримається"));
        }

        [TestCase(1, "Ядро втратило 1 життя")]
        [TestCase(4, "Ядро втратило 4 життя")]
        [TestCase(7, "Ядро втратило 7 життів")]
        public void LivesLost_AreCounted(int lost, string expected)
        {
            Consider(lost: lost);

            Assert.That(Intent(Wave((EnemyKind.Bit, 10))).Observation, Is.EqualTo(expected));
        }

        [Test]
        public void Dominating_StrongerWaveAndReward()
        {
            Learn();
            Consider(margin: 2f);

            var intent = Intent(Wave((EnemyKind.Bit, 10), (EnemyKind.Shield, 2)));

            Assert.That(intent.Mood, Is.EqualTo(SwarmMood.Pressing));
            Assert.That(intent.Reward, Is.EqualTo("+10% золота за ворогів"));
            Assert.That(intent.Observation, Is.EqualTo("Сильна оборона без втрат"));
            Assert.That(intent.Wave, Is.EqualTo("Звичайний склад\nРій сильнішає"));
        }

        [Test]
        public void T4_Struggling_WeakerWave_ThenNoChange()
        {
            Learn();
            Consider(lost: 3);
            var usual = Wave((EnemyKind.Bit, 10), (EnemyKind.Shield, 2));

            Assert.That(Intent(usual).Mood, Is.EqualTo(SwarmMood.Calm));
            Assert.That(Intent(usual).Wave, Is.EqualTo("Звичайний склад\nРій слабшає"));

            Consider();
            Assert.That(Intent(usual).Mood, Is.EqualTo(SwarmMood.Calm));
            Assert.That(Intent(usual).Wave, Is.EqualTo("Звичайний склад"), "k лишилося тим самим");
        }

        [Test]
        public void Boss_Announced()
        {
            Learn();
            Consider(tower: TowerKind.Impulse, share: 0.72f);
            var wave = Wave((EnemyKind.Boss, 1), (EnemyKind.Bit, 4), (EnemyKind.Jumper, 2));

            Assert.That(Intent(WithCounter(wave, 9), EnemyKind.Boss).Wave, Is.EqualTo("Ядро-бос\n+9 Стрибунів"));
        }

        [Test]
        public void Debuts_AreAnnounced()
        {
            var wave = Wave((EnemyKind.Bit, 4), (EnemyKind.Jumper, 2), (EnemyKind.Swarm, 1));

            Assert.That(Intent(wave, EnemyKind.Jumper, EnemyKind.Swarm).Wave, Is.EqualTo("Уперше: Стрибуни, Рійки"));
        }

        [Test]
        public void Debut_OfCounterEnemy_IsNotRepeated()
        {
            Learn();
            Consider(tower: TowerKind.Laser, share: 1f);

            Assert.That(Intent(WithCounter(Wave((EnemyKind.Bit, 4)), 2), EnemyKind.Shield, EnemyKind.Jumper).Wave,
                Is.EqualTo("+2 Щити\nУперше: Стрибуни"));
        }

        [TestCase(RouteTrend.Shortest, "Найкоротший шлях")]
        [TestCase(RouteTrend.North, "Обхід через північ")]
        [TestCase(RouteTrend.South, "Обхід через південь")]
        [TestCase(RouteTrend.Detour, "Шукає обхід")]
        public void Route_IsDescribed(RouteTrend trend, string expected) =>
            Assert.That(IntentText.For(_director, Wave((EnemyKind.Bit, 1)), NoDebuts, trend).Route, Is.EqualTo(expected));

        [TestCase(0, "Щитів")]
        [TestCase(1, "Щит")]
        [TestCase(2, "Щити")]
        [TestCase(4, "Щити")]
        [TestCase(5, "Щитів")]
        [TestCase(11, "Щитів")]
        [TestCase(12, "Щитів")]
        [TestCase(14, "Щитів")]
        [TestCase(20, "Щитів")]
        [TestCase(21, "Щит")]
        [TestCase(22, "Щити")]
        [TestCase(111, "Щитів")]
        public void Plural_Forms(int count, string expected) =>
            Assert.That(UkrainianPlural.Choose(count, "Щит", "Щити", "Щитів"), Is.EqualTo(expected));

        private SwarmIntent Intent(WavePurchases purchases, params EnemyKind[] debuts) =>
            IntentText.For(_director, purchases, debuts, RouteTrend.Shortest);

        // Три перші хвилі Директор лише дивиться.
        private void Learn()
        {
            for (var i = 0; i < 3; i++)
                Consider();
        }

        private void Consider(float margin = 1f, int lost = 0, TowerKind? tower = null, float share = 0f) =>
            _director.Consider(new WaveReport
            {
                Wave = _director.FactorByWave.Count,
                LivesLost = lost,
                LivesLeft = 20 - lost,
                MaxLives = 20,
                TowerDps = margin,
                Duration = 1f,
                WaveHealth = 1f,
                MainTower = tower,
                MainTowerShare = share,
            });

        private static WavePurchases Wave(params (EnemyKind kind, int count)[] counts)
        {
            var purchases = new WavePurchases(100);
            foreach (var (kind, count) in counts)
                purchases.Add(kind, count);
            return purchases;
        }

        private WavePurchases WithCounter(WavePurchases purchases, int count)
        {
            purchases.AddCounter(_director.Counter.Value, count);
            return purchases;
        }
    }
}
