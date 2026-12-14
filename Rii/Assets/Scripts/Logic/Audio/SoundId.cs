namespace Rii.Audio
{
    /// <summary>Звуки гри. За цими назвами шукаються файли геймдизайнера в Art/Audio.</summary>
    public enum SoundId
    {
        Laser,
        Impulse,
        Lag,
        Miner,
        EnemyDown,
        BossDown,
        CoreHit,
        Build,
        Upgrade,
        Sell,
        Click,

        /// <summary>Сигнал перед хвилею.</summary>
        WaveSoon,
        Victory,
        Defeat,
    }
}
