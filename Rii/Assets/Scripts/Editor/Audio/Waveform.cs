using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Rii.EditorTools
{
    /// <summary>
    /// Монофонічний звук, який складають із нот і шуму. У кільцевому звуці хвости нот
    /// переходять з кінця на початок, тому музика повторюється без шва.
    /// </summary>
    internal sealed class Waveform
    {
        public const int SampleRate = 44100;

        private readonly float[] _samples;
        private readonly bool _isLoop;

        public Waveform(float seconds, bool isLoop = false)
        {
            _samples = new float[Mathf.RoundToInt(seconds * SampleRate)];
            _isLoop = isLoop;
        }

        /// <param name="sample">Значення в момент t секунд від початку ноти.</param>
        public Waveform Add(float start, float duration, Func<float, float> sample)
        {
            var first = Mathf.RoundToInt(start * SampleRate);
            var count = Mathf.RoundToInt(duration * SampleRate);
            for (var i = 0; i < count; i++)
            {
                var index = first + i;
                if (_isLoop)
                    index %= _samples.Length;
                else if (index >= _samples.Length)
                    break;
                _samples[index] += sample(i / (float)SampleRate);
            }
            return this;
        }

        /// <summary>Прибирає високі частоти; у кільці фільтр спершу проходить коло, щоб не було клацання на шві.</summary>
        public Waveform LowPass(float cutoff)
        {
            var mix = 1f - Mathf.Exp(-2f * Mathf.PI * cutoff / SampleRate);
            var value = 0f;
            for (var pass = _isLoop ? 0 : 1; pass < 2; pass++)
            {
                for (var i = 0; i < _samples.Length; i++)
                {
                    value += (_samples[i] - value) * mix;
                    if (pass == 1)
                        _samples[i] = value;
                }
            }
            return this;
        }

        /// <summary>Додає інший звук тієї самої довжини.</summary>
        public Waveform Mix(Waveform other, float volume)
        {
            for (var i = 0; i < _samples.Length; i++)
                _samples[i] += other._samples[i] * volume;
            return this;
        }

        /// <summary>Відлуння: ще кілька тихіших копій через рівні проміжки.</summary>
        public Waveform Echo(float delay, float decay, int repeats)
        {
            var dry = (float[])_samples.Clone();
            var volume = decay;
            for (var r = 1; r <= repeats; r++, volume *= decay)
            {
                var shift = Mathf.RoundToInt(delay * r * SampleRate);
                for (var i = 0; i < dry.Length; i++)
                {
                    var index = i + shift;
                    if (_isLoop)
                        index %= dry.Length;
                    else if (index >= dry.Length)
                        break;
                    _samples[index] += dry[i] * volume;
                }
            }
            return this;
        }

        /// <summary>Вирівнює найгучнішу точку до peak і записує WAV, 16 біт моно.</summary>
        public void Save(string path, float peak)
        {
            var max = 1e-6f;
            foreach (var sample in _samples)
                max = Mathf.Max(max, Mathf.Abs(sample));

            // Одиночний звук згасає за останні 5 мс, щоб не клацнути.
            var fade = _isLoop ? 0 : SampleRate / 200;
            using var writer = new BinaryWriter(File.Create(path));
            var bytes = _samples.Length * 2;
            writer.Write(Encoding.ASCII.GetBytes("RIFF"));
            writer.Write(36 + bytes);
            writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(SampleRate);
            writer.Write(SampleRate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write(Encoding.ASCII.GetBytes("data"));
            writer.Write(bytes);
            for (var i = 0; i < _samples.Length; i++)
            {
                var tail = fade == 0 ? 1f : Mathf.Min(1f, (_samples.Length - 1 - i) / (float)fade);
                writer.Write((short)Mathf.RoundToInt(_samples[i] / max * peak * tail * short.MaxValue));
            }
        }
    }
}
