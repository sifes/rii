using UnityEngine;

namespace Rii.Game.Visual
{
    /// <summary>
    /// Тимчасова палітра прототипу за GDD: тло темно-синє, вежі бірюзові,
    /// Рій пурпурно-червоний, золото жовте. Фінальні кольори дасть геймдизайнер.
    /// </summary>
    public static class Palette
    {
        public static readonly Color Background = new Color32(0x0B, 0x10, 0x26, 0xFF);
        public static readonly Color Cell = new Color32(0x17, 0x21, 0x42, 0xFF);
        public static readonly Color Player = new Color32(0x2E, 0xE6, 0xD6, 0xFF);
        public static readonly Color Swarm = new Color32(0xE2, 0x33, 0x6B, 0xFF);
        public static readonly Color Gold = new Color32(0xFF, 0xD2, 0x3F, 0xFF);
        public static readonly Color Hover = new Color(1f, 1f, 1f, 0.55f);
        public static readonly Color Route = new Color(Swarm.r, Swarm.g, Swarm.b, 0.75f);
        public static readonly Color Allowed = new Color32(0x4C, 0xE0, 0x7A, 0xE6);
        public static readonly Color Denied = new Color32(0xFF, 0x4D, 0x4D, 0xE6);
    }

    /// <summary>Порядок малювання спрайтів: що лежить вище, те видно поверх.</summary>
    public static class SortingOrders
    {
        public const int Cells = 0;
        public const int Route = 5;
        public const int Markers = 10;
        public const int Towers = 12;
        public const int Enemies = 14;
        public const int Hover = 20;
    }
}
