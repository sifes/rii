using System;
using System.Collections.Generic;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>Перемикач, де з кількох варіантів вибрано рівно один.</summary>
    public sealed class SegmentSwitch : MonoBehaviour
    {
        private const float Gap = 4f;

        private readonly List<Image> _fills = new List<Image>();
        private readonly List<TMP_Text> _labels = new List<TMP_Text>();
        private UiFactory _ui;
        private Action<int> _onSelect;

        public int Selected { get; private set; }
        public IReadOnlyList<Component> Segments => _fills;

        public void Init(UiFactory ui, IReadOnlyList<string> options, int selected, Action<int> onSelect)
        {
            _ui = ui;
            _onSelect = onSelect;
            ui.FramedPanel(transform, "Back", Palette.Panel).Stretch();

            for (var i = 0; i < options.Count; i++)
            {
                var index = i;
                var slot = ui.Group(transform, "Slot" + (i + 1));
                slot.anchorMin = new Vector2(i / (float)options.Count, 0f);
                slot.anchorMax = new Vector2((i + 1f) / options.Count, 1f);
                slot.offsetMin = new Vector2(i == 0 ? Gap : Gap / 2f, Gap);
                slot.offsetMax = new Vector2(i == options.Count - 1 ? -Gap : -Gap / 2f, -Gap);

                var fill = ui.Panel(slot, "Fill", Color.clear, ui.Shapes.Panel, blocksClicks: true).Stretch();
                ui.MakeClickable(fill, () => Select(index));
                _fills.Add(fill);
                _labels.Add(ui.Label(slot, "Label", options[i], 18f, Palette.Text, align: TextAlignmentOptions.Center).Stretch());
            }
            Show(selected);
        }

        private void Select(int index)
        {
            if (index == Selected)
                return;

            Show(index);
            _onSelect(index);
        }

        private void Show(int index)
        {
            Selected = index;
            for (var i = 0; i < _fills.Count; i++)
            {
                var isSelected = i == index;
                _fills[i].color = isSelected ? Palette.Player : Color.clear;
                _labels[i].color = isSelected ? Palette.Background : Palette.Text;
                _ui.SetBold(_labels[i], isSelected);
            }
        }
    }
}
