using System;

namespace Rii.Adaptation
{
    /// <summary>Відмінок іменника після числа: 1 Щит, 2 Щити, 5 Щитів, 21 Щит.</summary>
    public static class UkrainianPlural
    {
        public static string Choose(int count, string one, string few, string many)
        {
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), count, "Кількість не може бути від'ємною");

            var tens = count % 100;
            if (tens >= 11 && tens <= 14)
                return many;
            switch (count % 10)
            {
                case 1: return one;
                case 2:
                case 3:
                case 4: return few;
                default: return many;
            }
        }
    }
}
