using System;
using System.Collections.Generic;

namespace Rii.Audio
{
    /// <summary>
    /// Не дає одному звуку лунати надто часто: сорок Лазерів, що стріляють разом, мають звучати
    /// як постріли, а не як шум. Різні звуки одне одному не заважають.
    /// </summary>
    public sealed class SoundLimiter
    {
        private readonly float _minInterval;
        private readonly Dictionary<SoundId, float> _lastPlayed = new Dictionary<SoundId, float>();

        public SoundLimiter(float minInterval)
        {
            if (!(minInterval >= 0f))
                throw new ArgumentOutOfRangeException(nameof(minInterval), minInterval, "Проміжок не може бути від'ємним");
            _minInterval = minInterval;
        }

        /// <param name="now">Час у секундах; він не йде назад.</param>
        /// <returns>true, якщо звук можна грати; тоді відлік починається заново.</returns>
        public bool TryPlay(SoundId sound, float now)
        {
            if (_lastPlayed.TryGetValue(sound, out var last) && now - last < _minInterval)
                return false;

            _lastPlayed[sound] = now;
            return true;
        }
    }
}
