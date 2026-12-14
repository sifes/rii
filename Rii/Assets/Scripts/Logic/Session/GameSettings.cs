using System;
using Rii.Waves;

namespace Rii.Session
{
    /// <summary>
    /// Налаштування гравця. Кожна зміна одразу йде у сховище, тому меню й рівень
    /// можуть мати власні екземпляри.
    /// </summary>
    public sealed class GameSettings
    {
        public const float DefaultVolume = 0.7f;

        private const string MusicKey = "settings.music";
        private const string EffectsKey = "settings.effects";
        private const string DifficultyKey = "settings.difficulty";

        private readonly ISettingsStore _store;

        public GameSettings(ISettingsStore store) =>
            _store = store ?? throw new ArgumentNullException(nameof(store));

        /// <summary>Гучність змінилася саме в цьому екземплярі.</summary>
        public event Action Changed;

        /// <summary>Гучність музики від 0 до 1.</summary>
        public float MusicVolume
        {
            get => Clamp01(_store.GetFloat(MusicKey, DefaultVolume));
            set
            {
                _store.SetFloat(MusicKey, Clamp01(value));
                Changed?.Invoke();
            }
        }

        /// <summary>Гучність ефектів від 0 до 1.</summary>
        public float EffectsVolume
        {
            get => Clamp01(_store.GetFloat(EffectsKey, DefaultVolume));
            set
            {
                _store.SetFloat(EffectsKey, Clamp01(value));
                Changed?.Invoke();
            }
        }

        /// <summary>Невідоме значення зі сховища читається як «Нормальна».</summary>
        public Difficulty Difficulty
        {
            get
            {
                var saved = (Difficulty)_store.GetInt(DifficultyKey, (int)Difficulty.Normal);
                return Enum.IsDefined(typeof(Difficulty), saved) ? saved : Difficulty.Normal;
            }
            set => _store.SetInt(DifficultyKey, (int)value);
        }

        private static float Clamp01(float value) => Math.Min(1f, Math.Max(0f, value));
    }
}
