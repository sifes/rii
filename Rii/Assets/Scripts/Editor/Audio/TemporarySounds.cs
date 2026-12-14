using System;
using System.Collections.Generic;
using Rii.Audio;
using UnityEngine;

namespace Rii.EditorTools
{
    /// <summary>
    /// Тимчасові звуки й музика з коду, доки немає фінальних. Повторне збирання дає ті самі файли:
    /// шум бере зі сталого зерна.
    /// </summary>
    internal static class TemporarySounds
    {
        public const string MenuMusic = "MenuMusic";
        public const string GameMusic = "GameMusic";

        private const float EffectPeak = 0.8f;
        private const float MusicPeak = 0.7f;

        // Акорди двох петель: Am F C G і Am F Dm E. Числа — ноти MIDI від баса до верху.
        private static readonly int[][] MenuChords = { new[] { 45, 57, 60, 64 }, new[] { 41, 57, 60, 65 }, new[] { 48, 55, 60, 64 }, new[] { 43, 55, 59, 62 } };
        private static readonly int[][] GameChords = { new[] { 45, 57, 60, 64 }, new[] { 41, 57, 60, 65 }, new[] { 38, 57, 62, 65 }, new[] { 40, 56, 59, 64 } };

        /// <summary>Записує всі звуки через save(назва, звук, найбільша гучність).</summary>
        public static void Generate(Action<string, Waveform, float> save)
        {
            foreach (var pair in Effects())
                save(pair.Key.ToString(), pair.Value, EffectPeak);
            save(MenuMusic, Menu(), MusicPeak);
            save(GameMusic, Game(), MusicPeak);
        }

        private static Dictionary<SoundId, Waveform> Effects() => new Dictionary<SoundId, Waveform>
        {
            [SoundId.Laser] = new Waveform(0.14f)
                .Add(0f, 0.14f, t => Square(Sweep(t, 1500f, 420f, 0.14f)) * Decay(t, 0.035f))
                .LowPass(5200f),
            [SoundId.Impulse] = new Waveform(0.5f)
                .Add(0f, 0.5f, t => Sine(Sweep(t, 170f, 45f, 0.35f)) * Decay(t, 0.13f))
                .Mix(new Waveform(0.5f).Add(0f, 0.4f, Noise(1, 0.07f)).LowPass(1400f), 0.9f),
            [SoundId.Lag] = new Waveform(0.45f)
                .Add(0f, 0.45f, t => (Triangle(Sweep(t, 620f, 180f, 0.45f)) + 0.5f * Triangle(Sweep(t, 634f, 176f, 0.45f)))
                                     * Swell(t, 0.04f, 0.14f))
                .LowPass(2600f),
            [SoundId.Miner] = new Waveform(0.32f)
                .Add(0f, 0.1f, t => Triangle(t * Note(83)) * Decay(t, 0.06f))
                .Add(0.07f, 0.25f, t => Triangle(t * Note(88)) * Decay(t, 0.08f)),
            [SoundId.EnemyDown] = new Waveform(0.24f)
                .Add(0f, 0.24f, t => Square(Sweep(t, 520f, 90f, 0.2f)) * Decay(t, 0.06f) * 0.6f)
                .Mix(new Waveform(0.24f).Add(0f, 0.2f, Noise(2, 0.04f)).LowPass(3800f), 0.8f),
            [SoundId.BossDown] = new Waveform(1.4f)
                .Add(0f, 1.4f, t => Sine(Sweep(t, 130f, 28f, 1.1f)) * Decay(t, 0.4f))
                .Mix(new Waveform(1.4f).Add(0f, 1.3f, Noise(3, 0.3f)).LowPass(1100f), 1.1f)
                .Mix(new Waveform(1.4f).Add(0.05f, 1f, t => Saw(Sweep(t, 440f, 55f, 0.9f), 12) * Decay(t, 0.25f)).LowPass(2000f), 0.4f),
            [SoundId.CoreHit] = new Waveform(0.55f)
                .Add(0f, 0.22f, t => Saw(t * 220f, 14) * Decay(t, 0.12f))
                .Add(0.16f, 0.38f, t => Saw(t * 155f, 14) * Decay(t, 0.16f))
                .LowPass(1900f),
            [SoundId.Build] = new Waveform(0.26f)
                .Add(0f, 0.09f, t => Triangle(t * Note(64)) * Decay(t, 0.05f))
                .Add(0.06f, 0.2f, t => Triangle(t * Note(71)) * Decay(t, 0.07f)),
            [SoundId.Upgrade] = new Waveform(0.5f)
                .Add(0f, 0.12f, t => Triangle(t * Note(69)) * Decay(t, 0.07f))
                .Add(0.08f, 0.12f, t => Triangle(t * Note(73)) * Decay(t, 0.07f))
                .Add(0.16f, 0.34f, t => Triangle(t * Note(76)) * Decay(t, 0.13f)),
            [SoundId.Sell] = new Waveform(0.34f)
                .Add(0f, 0.12f, t => Triangle(t * Note(76)) * Decay(t, 0.06f))
                .Add(0.08f, 0.26f, t => Triangle(t * Note(69)) * Decay(t, 0.09f)),
            [SoundId.Click] = new Waveform(0.06f)
                .Add(0f, 0.06f, t => Sine(Sweep(t, 1250f, 900f, 0.05f)) * Decay(t, 0.012f)),
            [SoundId.WaveSoon] = new Waveform(1.1f)
                .Add(0f, 0.3f, t => Horn(t, 57) * Swell(t, 0.02f, 0.16f))
                .Add(0.3f, 0.8f, t => Horn(t, 64) * Swell(t, 0.02f, 0.28f))
                .LowPass(2400f),
            [SoundId.Victory] = Jingle(new[] { 69, 73, 76, 81 }, 0.14f, 0.7f),
            [SoundId.Defeat] = Jingle(new[] { 64, 60, 57, 52 }, 0.22f, 0.9f),
        };

        private static Waveform Jingle(int[] notes, float step, float tail)
        {
            var sound = new Waveform(step * (notes.Length - 1) + tail + 0.2f);
            for (var i = 0; i < notes.Length; i++)
            {
                var note = notes[i];
                var length = i == notes.Length - 1 ? tail : step * 1.6f;
                sound.Add(i * step, length, t => Horn(t, note) * Swell(t, 0.01f, length * 0.35f));
            }
            return sound.LowPass(3600f);
        }

        // Спокійна петля: підкладка, повільне арпеджіо, бас на сильну долю.
        private static Waveform Menu()
        {
            const float beat = 60f / 92f;
            const int bars = 8;
            var length = bars * 4 * beat;
            var pad = new Waveform(length, isLoop: true);
            var arp = new Waveform(length, isLoop: true);
            var bass = new Waveform(length, isLoop: true);

            for (var bar = 0; bar < bars; bar++)
            {
                var chord = MenuChords[bar / 2 % MenuChords.Length];
                var start = bar * 4 * beat;
                if (bar % 2 == 0)
                    AddPad(pad, start, 8f * beat, chord);
                for (var step = 0; step < 8; step++)
                {
                    var note = chord[1 + new[] { 0, 1, 2, 1, 2, 1, 0, 2 }[step]] + 12;
                    arp.Add(start + step * beat / 2f, beat, t => Triangle(t * Note(note)) * Decay(t, 0.18f));
                }
                AddBass(bass, start, beat * 2f, chord[0]);
                AddBass(bass, start + beat * 2.5f, beat, chord[0]);
            }
            return pad.LowPass(1100f).Mix(arp.Echo(beat * 0.75f, 0.45f, 3), 0.28f).Mix(bass.LowPass(420f), 0.9f);
        }

        // Ігрова петля: рівний бас восьмими, барабани, арпеджіо шістнадцятими у другій половині.
        private static Waveform Game()
        {
            const float beat = 60f / 112f;
            const int bars = 16;
            var length = bars * 4 * beat;
            var pad = new Waveform(length, isLoop: true);
            var arp = new Waveform(length, isLoop: true);
            var bass = new Waveform(length, isLoop: true);
            var kick = new Waveform(length, isLoop: true);
            var snare = new Waveform(length, isLoop: true);
            var hat = new Waveform(length, isLoop: true);

            for (var bar = 0; bar < bars; bar++)
            {
                var chord = GameChords[bar / 2 % GameChords.Length];
                var start = bar * 4 * beat;
                if (bar % 2 == 0)
                    AddPad(pad, start, 8f * beat, chord);

                for (var step = 0; step < 8; step++)
                    AddBass(bass, start + step * beat / 2f, beat * 0.45f, chord[0] + (step % 4 == 3 ? 12 : 0));
                for (var step = 0; step < 4; step++)
                {
                    kick.Add(start + step * beat, 0.3f, t => Sine(Sweep(t, 130f, 42f, 0.1f)) * Decay(t, 0.09f));
                    hat.Add(start + (step + 0.5f) * beat, 0.08f, Noise(20 + step, 0.018f));
                    if (step % 2 == 1)
                        snare.Add(start + step * beat, 0.25f, Noise(30 + step, 0.06f));
                }

                // Перші вісім тактів лишають місце для голосу пострілів.
                var steps = bar < 8 ? 8 : 16;
                for (var step = 0; step < steps; step++)
                {
                    var note = chord[1 + step % 3] + (step % 8 >= 4 ? 24 : 12);
                    arp.Add(start + step * 4f * beat / steps, beat * 0.5f, t => Saw(t * Note(note), 6) * Decay(t, 0.08f));
                }
            }
            return pad.LowPass(900f)
                .Mix(bass.LowPass(650f), 1.1f)
                .Mix(kick, 0.95f)
                .Mix(snare.LowPass(4200f), 0.55f)
                .Mix(hat, 0.13f)
                .Mix(arp.LowPass(2600f).Echo(beat * 0.75f, 0.4f, 3), 0.2f);
        }

        private static void AddPad(Waveform pad, float start, float duration, int[] chord)
        {
            for (var i = 1; i < chord.Length; i++)
            {
                var pitch = Note(chord[i]);
                // Дві трохи розстроєні пилки — звичний звук синтвейву.
                pad.Add(start, duration + 0.6f, t =>
                    (Saw(t * pitch * 1.003f, 10) + Saw(t * pitch * 0.997f, 10)) * 0.16f *
                    Mathf.Clamp01(t / 0.5f) * Mathf.Clamp01((duration + 0.6f - t) / 0.6f));
            }
        }

        private static void AddBass(Waveform bass, float start, float duration, int note)
        {
            var pitch = Note(note);
            bass.Add(start, duration, t => Saw(t * pitch, 16) * 0.55f * Mathf.Clamp01(t / 0.005f) *
                                           Mathf.Clamp01((duration - t) / 0.02f) * (0.5f + 0.5f * Decay(t, 0.15f)));
        }

        // Аргумент осциляторів — фаза в повних обертах.
        private static float Sine(float phase) => Mathf.Sin(2f * Mathf.PI * Mathf.Repeat(phase, 1f));
        private static float Square(float phase) => Mathf.Repeat(phase, 1f) < 0.5f ? 0.7f : -0.7f;
        private static float Triangle(float phase) => 1f - 4f * Mathf.Abs(Mathf.Repeat(phase + 0.25f, 1f) - 0.5f);

        // Пилка з обмеженою кількістю гармонік не дає свисту на високих нотах.
        private static float Saw(float phase, int harmonics)
        {
            var turn = 2f * Mathf.PI * Mathf.Repeat(phase, 1f);
            var sum = 0f;
            for (var i = 1; i <= harmonics; i++)
                sum += Mathf.Sin(turn * i) / i;
            return sum * 0.6f;
        }

        private static float Horn(float t, int note) => Saw(t * Note(note), 10) + 0.6f * Saw(t * Note(note) * 1.004f, 10);

        // Фаза тону, висота якого експоненційно йде від from до to за duration.
        private static float Sweep(float t, float from, float to, float duration)
        {
            var rate = Mathf.Log(to / from) / duration;
            return from * (Mathf.Exp(rate * Mathf.Min(t, duration)) - 1f) / rate + to * Mathf.Max(0f, t - duration);
        }

        private static float Decay(float t, float time) => Mathf.Exp(-t / time) * Mathf.Clamp01(t / 0.002f);
        private static float Swell(float t, float attack, float time) => Mathf.Clamp01(t / attack) * Mathf.Exp(-Mathf.Max(0f, t - attack) / time);
        private static float Note(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

        private static Func<float, float> Noise(int seed, float decay)
        {
            var random = new System.Random(seed);
            return t => (float)(random.NextDouble() * 2.0 - 1.0) * Decay(t, decay);
        }
    }
}
