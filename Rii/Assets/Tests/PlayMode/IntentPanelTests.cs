using System.Collections;
using System.Linq;
using NUnit.Framework;
using Rii.Adaptation;
using Rii.Game.UI;
using Rii.Navigation;
using Rii.Waves;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

namespace Rii.Tests.PlayMode
{
    /// <summary>Панель намірів каже правду про наступну хвилю (GDD: «Панель намірів», T3–T5).</summary>
    public sealed class IntentPanelTests : Level1TestBase
    {
        private static readonly Vector2Int Danger = new Vector2Int(7, 4);

        private IntentPanel Panel => _session.Hud.Intents;

        [Test]
        public void Wave1_SwarmOnlyWatches()
        {
            Assert.That(Panel.Mood.Text, Is.EqualTo("Адаптація"));
            Assert.That(Panel.RewardText, Is.Empty);
            Assert.That(Panel.ObservationText, Is.EqualTo("Поки нічого, придивляється"));
            Assert.That(Panel.WaveCaption, Is.EqualTo("Наступна хвиля"));
            Assert.That(Panel.WaveText, Is.EqualTo("Лише Біти"));
            Assert.That(Panel.RouteText, Is.EqualTo("Найкоротший шлях"));
        }

        [Test]
        public void T3_OnlyLasers_PanelWarnsBeforeWave4()
        {
            PassWaves(3, TowerKind.Laser);

            Assert.That(_session.Waves.Wave, Is.EqualTo(4));
            Assert.That(Panel.ObservationText, Is.EqualTo("100% шкоди — від\u00A0Лазерів"));
            Assert.That(Panel.WaveText, Is.EqualTo("+2 Щити"));
        }

        [Test]
        public void EveryWave_PromisedCounterComes()
        {
            var shields = 0;
            _session.Waves.SpawnRequested += kind => shields += kind == EnemyKind.Shield ? 1 : 0;

            while (_session.Waves.Wave < _session.Waves.TotalWaves)
            {
                var wave = _session.Waves.Wave;
                var extra = _session.Planner.Purchases(wave).CounterCount;
                // Звичайний склад тієї самої хвилі, без контрпіку.
                var usual = new MixPlanner(new WaveRules(), () => new WaveDemand(_session.Director.Factor),
                    _session.EnemyConfigs.ToDictionary(config => config.Kind, config => config.Price),
                    Mix(), bossWave: 15).Purchases(wave).CountOf(EnemyKind.Shield);
                if (extra > 0)
                    Assert.That(Panel.WaveText, Does.Contain($"+{extra} Щит"), $"Хвиля {wave}");

                shields = 0;
                PassWave(TowerKind.Laser);
                Assert.That(shields, Is.EqualTo(usual + extra), $"Хвиля {wave}");
            }
        }

        [Test]
        public void Attack_KeepsPromise_ChangesCaption()
        {
            PassWaves(3, TowerKind.Laser);

            _session.Waves.StartWaveNow();

            Assert.That(Panel.WaveCaption, Is.EqualTo("Ця хвиля"));
            Assert.That(Panel.WaveText, Is.EqualTo("+2 Щити"));
        }

        [Test]
        public void T4_Mood_FollowsFactor()
        {
            PassWaves(3, TowerKind.Lag);
            _session.Waves.StartWaveNow();
            _session.Lives.Lose(3);
            Assert.That(Panel.Mood.Text, Is.EqualTo("Адаптація"), "Рій вирішує лише після хвилі");
            PassWave(TowerKind.Lag);

            Assert.That(_session.Director.Mood, Is.EqualTo(SwarmMood.Calm));
            Assert.That(Panel.Mood.Text, Is.EqualTo("Спокій"));
            Assert.That(Panel.WaveText, Is.EqualTo("Уперше: Стрибуни\nРій слабшає"));
        }

        [Test]
        public void T5_Dominating_ShowsPressureAndReward()
        {
            Dominate();

            Assert.That(Panel.Mood.Text, Is.EqualTo("Натиск"));
            Assert.That(Panel.RewardText, Is.EqualTo("+10% золота за ворогів"));
            Assert.That(Panel.WaveText, Does.EndWith("Рій сильнішає"));
        }

        [Test]
        public void LastWave_AnnouncesBoss()
        {
            PassWaves(14, TowerKind.Impulse);

            Assert.That(Panel.WaveText, Does.StartWith("Ядро-бос\n+"));
        }

        [Test]
        public void TowerPlaced_RouteLineUpdates()
        {
            // Уся шкода хвилі 1 — на одній клітинці прямого маршруту.
            _session.Waves.StartWaveNow();
            while (_session.Waves.Phase == WavePhase.Attack)
            {
                _session.Waves.Tick(0.5f);
                foreach (var enemy in _session.Enemies.Alive.ToArray())
                {
                    enemy.Tick(Danger.x / enemy.Config.Speed);
                    enemy.TakeDamage(1000f, TowerKind.Laser);
                }
            }
            Assert.That(_session.RouteTrend, Is.Not.EqualTo(RouteTrend.Shortest));
            Assert.That(Panel.RouteText, Is.Not.EqualTo("Найкоротший шлях"));
            var before = _session.RouteTrend;

            // Стіна з того боку, куди Рій зібрався: тепер обхід лише з іншого.
            _session.Wallet.Add(5000);
            var rows = before == RouteTrend.North ? new[] { 5, 6, 7, 8 } : new[] { 3, 2, 1, 0 };
            foreach (var y in rows)
                Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(Danger.x, y)), Is.True);

            Assert.That(_session.RouteTrend, Is.Not.EqualTo(before));
            Assert.That(Panel.RouteText, Is.EqualTo(_session.RouteTrend == RouteTrend.North
                ? "Обхід через північ"
                : "Обхід через південь"));
        }

        [UnityTest]
        public IEnumerator LongestText_FitsPanel_NotUnderHint()
        {
            Panel.Show(new SwarmIntent
            {
                Mood = SwarmMood.Pressing,
                Reward = "+100% золота за ворогів",
                Observation = "100% шкоди — від\u00A0Імпульсів",
                Wave = "+10 груп Рійків\nУперше: Щити, Стрибуни\nРій сильнішає",
                Route = "Обхід через південь",
            }, isWaveComing: true);
            yield return null;
            yield return null;

            Assert.That(_session.Hud.Hint.IsVisible, Is.True);
            var hint = Corners(_session.Hud.Hint.transform);
            var last = Corners(Panel.LastLine);
            Assert.That(last[0].y, Is.GreaterThan(hint[1].y), "Останній рядок заходить на підказку");

            var mood = (RectTransform)Panel.Mood.transform;
            Assert.That(mood.rect.height, Is.EqualTo(30f).Within(0.01f));

            var panel = Corners(Panel.transform);
            foreach (var label in Panel.GetComponentsInChildren<TMP_Text>())
            {
                var right = label.transform.TransformPoint(label.textBounds.max).x;
                Assert.That(right, Is.LessThanOrEqualTo(panel[2].x + 1e-3f), label.text);
            }
        }

        [UnityTest]
        public IEnumerator Snapshots_SavedToLogs()
        {
            yield return SaveSnapshot("intents-wave1.png");

            Dominate();
            yield return SaveSnapshot("intents-pressing.png");

            PassWave(TowerKind.Laser);
            yield return SaveSnapshot("intents-counter.png");

            _session.Waves.StartWaveNow();
            yield return SaveSnapshot("intents-attack.png");

            for (var i = 0; i < 4; i++)
            {
                _session.Waves.StartWaveNow();
                _session.Lives.Lose(3);
                PassWave(TowerKind.Lag);
            }
            yield return SaveSnapshot("intents-calm.png");

            while (_session.Waves.Wave < _session.Waves.TotalWaves)
                PassWave(TowerKind.Impulse);
            yield return SaveSnapshot("intents-boss.png");
        }

        // Чотири Лазери дають на 4-й хвилі запас оборони понад 1,5.
        private void Dominate()
        {
            _session.Wallet.Add(1000);
            foreach (var x in new[] { 5, 6, 7, 8 })
                Assert.That(_session.TowerBuilder.TryPlace(new Vector2Int(x, 6)), Is.True);
            while (_session.Waves.Wave < 5)
                PassWave(TowerKind.Impulse);
        }

        private void PassWaves(int count, TowerKind killer)
        {
            for (var i = 0; i < count; i++)
                PassWave(killer);
        }

        private static MixShare[] Mix() => new[]
        {
            new MixShare(EnemyKind.Shield, 4, 30),
            new MixShare(EnemyKind.Jumper, 5, 20),
            new MixShare(EnemyKind.Swarm, 6, 20),
        };

        private static Vector3[] Corners(Transform target)
        {
            var corners = new Vector3[4];
            ((RectTransform)target).GetWorldCorners(corners);
            return corners;
        }
    }
}
