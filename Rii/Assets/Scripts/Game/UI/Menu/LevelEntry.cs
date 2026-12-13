using System;
using Rii.Game.Config;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Рівень у меню. Без сцени його ще немає: картка показує «Скоро».</summary>
    [Serializable]
    public sealed class LevelEntry
    {
        [SerializeField] private string title;
        [SerializeField] private string scene;
        [SerializeField] private LevelConfig level;
        [SerializeField] private WaveConfig waves;

        public string Title => title;
        public string Scene => scene;
        public LevelConfig Level => level;
        public WaveConfig Waves => waves;
        public bool IsPlayable => !string.IsNullOrEmpty(scene) && level != null && waves != null;
    }
}
