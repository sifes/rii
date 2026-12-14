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
        public static readonly Color SwarmSlowed = new Color32(0xF3, 0xA6, 0xC0, 0xFF);
        public static readonly Color Gold = new Color32(0xFF, 0xD2, 0x3F, 0xFF);
        public static readonly Color Hover = new Color(1f, 1f, 1f, 0.55f);
        public static readonly Color Route = new Color(Swarm.r, Swarm.g, Swarm.b, 0.75f);
        public static readonly Color Allowed = new Color32(0x4C, 0xE0, 0x7A, 0xE6);
        public static readonly Color Denied = new Color32(0xFF, 0x4D, 0x4D, 0xE6);
        public static readonly Color Beam = new Color32(0xB8, 0xFF, 0xF8, 0xFF);
        public static readonly Color Range = new Color(Player.r, Player.g, Player.b, 0.7f);
        public static readonly Color HealthFill = new Color32(0x4C, 0xE0, 0x7A, 0xFF);
        public static readonly Color HealthBack = new Color32(0x05, 0x08, 0x14, 0xE6);

        /// <summary>Силует вежі, яку збираються поставити.</summary>
        public static readonly Color Ghost = new Color(Player.r, Player.g, Player.b, 0.5f);

        public static readonly Color Panel = new Color32(0x11, 0x1A, 0x36, 0xFF);
        public static readonly Color Line = new Color32(0x2B, 0x3B, 0x6B, 0xFF);
        public static readonly Color Text = new Color32(0xEA, 0xF2, 0xFF, 0xFF);
        public static readonly Color TextMuted = new Color32(0x93, 0xA6, 0xCC, 0xFF);
        public static readonly Color IconMuted = new Color32(0x4A, 0x5C, 0x86, 0xFF);
        public static readonly Color Unaffordable = new Color32(0xFF, 0x4D, 0x4D, 0xFF);

        /// <summary>Тло вибраної картки й увімкненої кнопки.</summary>
        public static readonly Color ActiveFill = new Color32(0x17, 0x42, 0x4F, 0xFF);

        /// <summary>Тло стану «Адаптація»: чверть кольору Рою на панелі.</summary>
        public static readonly Color AdaptingFill = new Color32(0x45, 0x20, 0x43, 0xFF);
        public static readonly Color HintFill = new Color32(0x26, 0x2A, 0x37, 0xFF);
        public static readonly Color Shade = new Color32(0x06, 0x09, 0x17, 0xCC);
    }

    /// <summary>Порядок малювання спрайтів: що лежить вище, те видно поверх.</summary>
    public static class SortingOrders
    {
        public const int Cells = 0;
        public const int Heat = 1;
        public const int HeatNumbers = 2;
        public const int Range = 3;
        public const int Route = 5;
        public const int Markers = 10;
        public const int Towers = 12;
        public const int Enemies = 14;
        public const int Effects = 15;
        public const int Beam = 16;
        public const int HpBarBack = 17;
        public const int HpBarFill = 18;
        public const int Ghost = 19;
        public const int Hover = 20;
        public const int Interface = 100;
    }
}
