using System;
using System.Collections.Generic;
using System.Linq;

namespace Rii.Waves
{
    /// <summary>
    /// Пам'ятає, на якій хвилі кожен ворог вийшов уперше. Через контрпік це буває
    /// раніше, ніж у звичайному складі, тому з конфігу хвиль цього не дізнатися.
    /// </summary>
    public sealed class EnemyDebuts
    {
        private readonly Dictionary<EnemyKind, int> _firstWave = new Dictionary<EnemyKind, int>();

        /// <summary>Кого гравець побачить уперше саме на цій хвилі. Питати можна скільки завгодно разів.</summary>
        public IReadOnlyList<EnemyKind> On(int wave, WavePurchases purchases)
        {
            if (purchases == null)
                throw new ArgumentNullException(nameof(purchases));

            foreach (var kind in purchases.Counts.Keys)
                if (!_firstWave.ContainsKey(kind))
                    _firstWave.Add(kind, wave);
            return _firstWave.Where(debut => debut.Value == wave).Select(debut => debut.Key).OrderBy(kind => kind).ToArray();
        }
    }
}
