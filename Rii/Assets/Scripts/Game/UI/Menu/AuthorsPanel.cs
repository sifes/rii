using System;
using Rii.Game.Visual;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Автори гри та їхні ролі.</summary>
    public sealed class AuthorsPanel : MonoBehaviour
    {
        private const float RowHeight = 86f;
        private const float RowStep = 102f;
        private const float RowPadding = 24f;

        private static readonly (string Name, string Role)[] Authors =
        {
            ("Король Олександр Володимирович", "Розробник"),
            ("Сюсюков Володимир Володимирович", "Геймдизайнер, UI та арт"),
            ("Сафронов Михайло Ігорович", "QA і менеджер проєкту"),
        };

        public UiButton BackButton { get; private set; }

        public void Init(UiFactory ui, Action onBack)
        {
            BackButton = ui.Header(transform, "Автори", onBack);
            for (var i = 0; i < Authors.Length; i++)
            {
                var row = ui.FramedPanel(transform, "Author" + (i + 1), Palette.Panel)
                    .PlaceRow(80f + i * RowStep, RowHeight).transform;
                ui.Label(row, "Name", Authors[i].Name, 22f, Palette.Text, true).PlaceRow(18f, 28f, RowPadding);
                ui.Label(row, "Role", Authors[i].Role, 17f, Palette.TextMuted).PlaceRow(48f, 22f, RowPadding);
            }
        }
    }
}
