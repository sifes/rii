namespace Rii.Adaptation
{
    /// <summary>Усе, що Рій розповідає гравцю про хвилю (GDD: «Панель намірів»).</summary>
    public sealed class SwarmIntent
    {
        public SwarmMood Mood { get; set; }

        /// <summary>Надбавка до золота за ворогів; порожньо, якщо її немає.</summary>
        public string Reward { get; set; }

        /// <summary>Що Рій помітив у грі гравця на попередній хвилі.</summary>
        public string Observation { get; set; }

        /// <summary>Чим хвиля відрізняється від звичайної, по рядку на кожну відмінність.</summary>
        public string Wave { get; set; }

        public string Route { get; set; }
    }
}
