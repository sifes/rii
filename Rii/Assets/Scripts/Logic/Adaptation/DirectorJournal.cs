using System;
using System.Collections.Generic;
using System.Linq;
using Rii.Waves;

namespace Rii.Adaptation
{
    /// <summary>Рішення Директора після однієї хвилі: що він побачив і що з цього вирішив.</summary>
    public sealed class JournalEntry
    {
        public int Wave { get; set; }

        /// <summary>Запас оборони M.</summary>
        public float Margin { get; set; }

        public int LivesLost { get; set; }

        /// <summary>Коефіцієнт k, з яким пройшла ця хвиля.</summary>
        public float FactorBefore { get; set; }

        /// <summary>Коефіцієнт k наступної хвилі.</summary>
        public float Factor { get; set; }

        public SwarmMood Mood { get; set; }
        public int RewardBonusPercent { get; set; }

        /// <summary>Кого й скільки додано проти головної вежі, наприклад «+2 Щити»; null, якщо нікого.</summary>
        public string Counter { get; set; }
    }

    /// <summary>Журнал Директора: по рядку на кожну закінчену хвилю. Його показує шар F3 і пише консоль редактора.</summary>
    public sealed class DirectorJournal
    {
        private readonly List<JournalEntry> _entries = new List<JournalEntry>();

        /// <summary>З'явився новий рядок.</summary>
        public event Action<JournalEntry> Added;

        public IReadOnlyList<JournalEntry> Entries => _entries;

        /// <summary>Не більше count останніх рядків, від давнішого до новішого.</summary>
        public IEnumerable<JournalEntry> Latest(int count) => _entries.Skip(Math.Max(0, _entries.Count - count));

        /// <summary>Записує рішення щодо щойно оціненої хвилі.</summary>
        /// <param name="director">Директор, який уже оцінив хвилю.</param>
        /// <param name="next">План наступної хвилі.</param>
        public void Record(Director director, WavePurchases next)
        {
            if (director == null)
                throw new ArgumentNullException(nameof(director));
            if (next == null)
                throw new ArgumentNullException(nameof(next));
            var report = director.LastReport;
            if (report == null)
                throw new InvalidOperationException("Директор ще не оцінив жодної хвилі");

            var entry = new JournalEntry
            {
                Wave = report.Wave,
                Margin = report.Margin,
                LivesLost = report.LivesLost,
                FactorBefore = director.FactorByWave[report.Wave - 1],
                Factor = director.Factor,
                Mood = director.Mood,
                RewardBonusPercent = director.RewardBonusPercent,
                Counter = IntentText.CounterLine(director, next),
            };
            _entries.Add(entry);
            Added?.Invoke(entry);
        }
    }
}
