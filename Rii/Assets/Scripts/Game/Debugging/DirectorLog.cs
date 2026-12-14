#if UNITY_EDITOR
using System.Globalization;
using Rii.Adaptation;
using UnityEngine;

namespace Rii.Game.Debugging
{
    /// <summary>Дублює журнал Директора в консоль редактора: рядок після кожної хвилі.</summary>
    public static class DirectorLog
    {
        public static void Write(JournalEntry entry) => Debug.Log(string.Format(CultureInfo.InvariantCulture,
            "Рій, хвиля {0}: запас M = {1:0.00}, втрачено життів {2}, k {3:0.00} → {4:0.00}, стан {5}, надбавка {6}%, контрпік {7}",
            entry.Wave, entry.Margin, entry.LivesLost, entry.FactorBefore, entry.Factor, entry.Mood,
            entry.RewardBonusPercent, entry.Counter ?? "немає"));
    }
}
#endif
