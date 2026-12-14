using System.Globalization;
using System.Linq;
using Rii.Adaptation;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Журнал Директора за макетом docs/mockups/etap-4.pen: п'ять останніх хвиль. Вмикає його шар F3.</summary>
    public sealed class JournalPanel : MonoBehaviour
    {
        public const int Rows = 5;
        public const float Width = 356f;
        public const float Height = 174f;

        private const float Padding = 12f;
        private const float RowHeight = 22f;
        private const float HeaderTop = 34f;

        private static readonly string[] Captions = { "Хвиля", "Запас", "Втрати", "Сила", "Контрпік" };
        private static readonly float[] Columns = { 0f, 56f, 116f, 176f, 232f };

        private readonly TMP_Text[,] _cells = new TMP_Text[Rows, 5];
        private DirectorJournal _journal;

        public void Init(UiFactory ui, DirectorJournal journal)
        {
            _journal = journal;
            ui.FramedPanel(transform, "Fill", Palette.Panel).Stretch();
            ui.Label(transform, "Title", "Журнал Директора", 15f, Palette.Text, true)
                .PlaceRow(Padding, 20f, Padding, Padding);

            for (var column = 0; column < Columns.Length; column++)
            {
                PlaceCell(ui.Label(transform, "Caption", Captions[column], 13f, Palette.TextMuted), column, HeaderTop);
                for (var row = 0; row < Rows; row++)
                {
                    _cells[row, column] = ui.Label(transform, "Cell", string.Empty, 13f, Palette.Text);
                    PlaceCell(_cells[row, column], column, HeaderTop + RowHeight * (row + 1));
                }
            }

            _journal.Added += OnAdded;
            Refresh();
        }

        /// <summary>Текст рядка через пробіл; порожньо, якщо такого рядка ще немає.</summary>
        public string RowText(int row) =>
            string.Join(" ", Enumerable.Range(0, Columns.Length).Select(column => _cells[row, column].text)).Trim();

        private void OnDestroy()
        {
            if (_journal != null)
                _journal.Added -= OnAdded;
        }

        private void OnAdded(JournalEntry entry) => Refresh();

        private void Refresh()
        {
            var entries = _journal.Latest(Rows).ToArray();
            for (var row = 0; row < Rows; row++)
            {
                var entry = row < entries.Length ? entries[row] : null;
                _cells[row, 0].text = entry?.Wave.ToString() ?? string.Empty;
                _cells[row, 1].text = entry == null ? string.Empty : Number(entry.Margin);
                _cells[row, 2].text = entry?.LivesLost.ToString() ?? string.Empty;
                _cells[row, 3].text = entry == null ? string.Empty : Number(entry.Factor);
                _cells[row, 4].text = entry == null ? string.Empty : entry.Counter ?? "—";
            }
        }

        private static string Number(float value) =>
            value.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

        private static void PlaceCell(TMP_Text cell, int column, float top) =>
            cell.PlaceRow(top, RowHeight, Padding + Columns[column]);
    }
}
