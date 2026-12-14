using Rii.Game.Visual;
using TMPro;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Підказки новачку на хвилях 1–3, внизу правої панелі.</summary>
    public sealed class HintBar : MonoBehaviour
    {
        private const float Padding = 14f;

        // Порядок — номер хвилі. Тексти затверджено на макеті.
        private static readonly string[] Hints =
        {
            "Вибери вежу внизу або клавішею 1–4 і постав її біля пунктиру",
            "Вежа — це стіна. Змусь Рій іти довшою дорогою",
            "Із наступної хвилі прийдуть Щити: Лазер б’є їх утричі слабше",
        };

        private TMP_Text _text;

        public bool IsVisible => gameObject.activeSelf;
        public string Text => _text.text;

        public void Init(UiFactory ui)
        {
            ui.Panel(transform, "Fill", Palette.HintFill, ui.Shapes.Panel).Stretch();
            ui.Panel(transform, "Frame", Palette.Gold, ui.Shapes.Frame).Stretch();
            ui.Panel(transform, "Lamp", Palette.Gold, ui.Shapes.Lamp)
                .Place(new Vector2(0f, 1f), Padding, Padding, 20f, 20f);
            ui.Label(transform, "Title", "Підказка", 15f, Palette.Gold, true).PlaceRow(Padding, 20f, 42f, Padding);

            _text = ui.Label(transform, "Text", string.Empty, 16f, Palette.Text, align: TextAlignmentOptions.TopLeft)
                .Stretch(Padding, 42f, Padding, Padding);
            _text.textWrappingMode = TextWrappingModes.Normal;
            _text.lineSpacing = 12f;
        }

        /// <summary>Показує підказку хвилі або ховає панель, якщо для неї підказки немає.</summary>
        public void ShowFor(int wave)
        {
            var hasHint = wave >= 1 && wave <= Hints.Length;
            gameObject.SetActive(hasHint);
            if (hasHint)
                _text.text = Hints[wave - 1];
        }
    }
}
