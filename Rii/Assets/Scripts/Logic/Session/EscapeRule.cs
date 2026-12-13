namespace Rii.Session
{
    public enum EscapeAction
    {
        None,
        CloseSettings,
        Resume,
        Deselect,
        Pause,
    }

    /// <summary>
    /// Що робить Esc на рівні. Скасовує найближче: спершу закриває те, що відкрито поверх гри,
    /// потім знімає вибір вежі, і лише тоді ставить паузу.
    /// </summary>
    public static class EscapeRule
    {
        public static EscapeAction Decide(bool settingsOpen, bool paused, bool towerSelected, bool finished)
        {
            if (finished)
                return EscapeAction.None;
            if (settingsOpen)
                return EscapeAction.CloseSettings;
            if (paused)
                return EscapeAction.Resume;
            return towerSelected ? EscapeAction.Deselect : EscapeAction.Pause;
        }
    }
}
