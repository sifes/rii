using System;

namespace Rii.Economy
{
    /// <summary>
    /// Надбавка до нагороди за ворогів. Частки золота накопичуються, а не згорають:
    /// десять Бітів по 5 золота з надбавкою 10% дають рівно 55.
    /// </summary>
    public sealed class RewardBonus
    {
        private int _percent;

        // Соті частки золота, які ще не склалися в ціле.
        private int _pending;

        /// <summary>Надбавка у відсотках; 0 — нагорода звичайна.</summary>
        public int Percent
        {
            get => _percent;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Надбавка не може бути від'ємною");
                _percent = value;
            }
        }

        /// <summary>Скільки золота дати за ворога з такою нагородою.</summary>
        public int Apply(int reward)
        {
            if (reward < 0)
                throw new ArgumentOutOfRangeException(nameof(reward), reward, "Нагорода не може бути від'ємною");

            _pending += reward * _percent;
            var extra = _pending / 100;
            _pending -= extra * 100;
            return reward + extra;
        }
    }
}
