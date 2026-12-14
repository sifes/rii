using System;

namespace Rii.Audio
{
    /// <summary>Переводить положення повзунка в децибели мікшера.</summary>
    public static class VolumeCurve
    {
        /// <summary>Найтихіше, що вміє мікшер Unity: практично тиша.</summary>
        public const float SilenceDecibels = -80f;

        /// <param name="volume">Гучність від 0 до 1; 0,5 — удвічі менша амплітуда.</param>
        public static float ToDecibels(float volume)
        {
            if (float.IsNaN(volume) || volume <= 0f)
                return SilenceDecibels;
            return Math.Max(SilenceDecibels, 20f * (float)Math.Log10(Math.Min(1f, volume)));
        }
    }
}
