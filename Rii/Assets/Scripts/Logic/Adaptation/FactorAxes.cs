using System;
using System.Collections.Generic;
using System.Linq;

namespace Rii.Adaptation
{
    /// <summary>
    /// Осі графіка сили Рою: номер хвилі й k переводяться в частки від 0 до 1.
    /// Масштаб задають межі k і кількість хвиль рівня, тому графіки різних ігор можна порівнювати.
    /// </summary>
    public sealed class FactorAxes
    {
        private const int TickStep = 5;

        private readonly FactorRange _range;
        private readonly int _totalWaves;

        public FactorAxes(FactorRange range, int totalWaves)
        {
            if (totalWaves < 1)
                throw new ArgumentOutOfRangeException(nameof(totalWaves), totalWaves, "Потрібна хоча б одна хвиля");

            _range = range;
            _totalWaves = totalWaves;
        }

        /// <summary>Рівні k, які варто підписати: верхня межа, старт і нижня межа без повторів.</summary>
        public IReadOnlyList<float> Levels => new[] { _range.Max, _range.Start, _range.Min }.Distinct().ToArray();

        /// <summary>Хвилі, які варто підписати: перша, кожна п'ята й остання.</summary>
        public IReadOnlyList<int> Ticks =>
            // Сусідній з останньою підпис зайвий: вони б злиплися.
            Enumerable.Range(1, _totalWaves)
                .Where(wave => wave == 1 || wave == _totalWaves || (wave % TickStep == 0 && wave < _totalWaves - 1))
                .ToArray();

        /// <summary>Місце хвилі: 0 — перша, 1 — остання.</summary>
        public float X(int wave)
        {
            if (wave < 1 || wave > _totalWaves)
                throw new ArgumentOutOfRangeException(nameof(wave), wave, $"Хвилі рахуємо від 1 до {_totalWaves}");
            return _totalWaves == 1 ? 0f : (wave - 1f) / (_totalWaves - 1f);
        }

        /// <summary>Висота k: 0 — нижня межа, 1 — верхня.</summary>
        public float Y(float factor)
        {
            var height = _range.Max - _range.Min;
            return height > 0f ? Math.Min(1f, Math.Max(0f, (factor - _range.Min) / height)) : 0.5f;
        }
    }
}
