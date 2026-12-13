using System;
using System.Collections.Generic;
using Rii.Adaptation;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>Індикатор стану Рою: Спокій, Адаптація або Натиск.</summary>
    public sealed class MoodScale : MonoBehaviour
    {
        private const float Gap = 4f;

        // Кути вдвічі менші, ніж у карток.
        private const float Sharpness = 2f;

        private static readonly string[] Names = { "Спокій", "Адаптація", "Натиск" };

        private readonly List<Chip> _chips = new List<Chip>();
        private UiFactory _ui;

        public SwarmMood Mood { get; private set; }

        /// <summary>Назва стану, яку зараз виділено.</summary>
        public string Text => Names[(int)Mood];

        public void Init(UiFactory ui)
        {
            _ui = ui;
            var row = gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = Gap;
            row.childControlWidth = row.childControlHeight = true;

            foreach (var chipName in Names)
            {
                var slot = ui.Group(transform, chipName);
                slot.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

                const float spread = -UiShapes.GlowSpread / Sharpness;
                var glow = ui.Panel(slot, "Glow", Palette.Swarm, ui.Shapes.Glow).Stretch(spread, spread, spread, spread);
                var fill = ui.Panel(slot, "Fill", Palette.Cell, ui.Shapes.Panel).Stretch();
                var frame = ui.Panel(slot, "Frame", Palette.Swarm, ui.Shapes.BoldFrame).Stretch();
                glow.pixelsPerUnitMultiplier = fill.pixelsPerUnitMultiplier = frame.pixelsPerUnitMultiplier = Sharpness;
                var label = ui.Label(slot, "Label", chipName, 12.5f, Palette.TextMuted, align: TextAlignmentOptions.Center).Stretch();
                _chips.Add(new Chip { Glow = glow, Fill = fill, Frame = frame, Label = label });
            }
            Show(SwarmMood.Adapting);
        }

        public void Show(SwarmMood mood)
        {
            Mood = mood;
            for (var i = 0; i < _chips.Count; i++)
            {
                var chip = _chips[i];
                var isActive = i == (int)mood;
                chip.Glow.enabled = isActive && mood == SwarmMood.Pressing;
                chip.Frame.enabled = isActive && mood == SwarmMood.Adapting;
                chip.Fill.color = isActive ? FillOf(mood) : Palette.Cell;
                chip.Label.color = !isActive ? Palette.TextMuted : mood == SwarmMood.Calm ? Palette.Background : Color.white;
                _ui.SetBold(chip.Label, isActive);
            }
        }

        private static Color FillOf(SwarmMood mood)
        {
            switch (mood)
            {
                case SwarmMood.Calm: return Palette.Player;
                case SwarmMood.Adapting: return Palette.AdaptingFill;
                case SwarmMood.Pressing: return Palette.Swarm;
                default: throw new ArgumentOutOfRangeException(nameof(mood), mood, "Невідомий стан Рою");
            }
        }

        private sealed class Chip
        {
            public Image Glow;
            public Image Fill;
            public Image Frame;
            public TMP_Text Label;
        }
    }
}
