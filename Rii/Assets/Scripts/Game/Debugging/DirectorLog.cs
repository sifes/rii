#if UNITY_EDITOR
using System.Globalization;
using Rii.Adaptation;
using UnityEngine;

namespace Rii.Game.Debugging
{
    /// <summary>Журнал рішень Директора в консолі редактора: рядок після кожної хвилі.</summary>
    public static class DirectorLog
    {
        public static void Write(WaveReport report, Director director)
        {
            var before = director.FactorByWave[report.Wave - 1];
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "Рій, хвиля {0}: запас M = {1:0.00}, втрачено життів {2}, k {3:0.00} → {4:0.00}, стан {5}, надбавка {6}%, контрпік {7}",
                report.Wave, report.Margin, report.LivesLost, before, director.Factor, director.Mood, director.RewardBonusPercent,
                director.Counter?.ToString() ?? "немає"));
        }
    }
}
#endif
