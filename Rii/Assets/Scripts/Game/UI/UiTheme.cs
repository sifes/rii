using TMPro;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Шрифти інтерфейсу. Ассет збирає меню «Rii → Зібрати ассети інтерфейсу».</summary>
    public sealed class UiTheme : ScriptableObject
    {
        [SerializeField] private TMP_FontAsset regular;
        [SerializeField] private TMP_FontAsset bold;

        public TMP_FontAsset Regular => regular;
        public TMP_FontAsset Bold => bold;

        public bool IsComplete => regular != null && bold != null;

        public void SetFonts(TMP_FontAsset regularFont, TMP_FontAsset boldFont)
        {
            regular = regularFont;
            bold = boldFont;
        }
    }
}
