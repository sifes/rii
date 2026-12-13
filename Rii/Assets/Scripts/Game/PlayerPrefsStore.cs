using Rii.Session;
using UnityEngine;

namespace Rii.Game
{
    /// <summary>Налаштування в PlayerPrefs. Записує одразу, щоб збій гри їх не втратив.</summary>
    public sealed class PlayerPrefsStore : ISettingsStore
    {
        public float GetFloat(string key, float fallback) => PlayerPrefs.GetFloat(key, fallback);

        public void SetFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }

        public int GetInt(string key, int fallback) => PlayerPrefs.GetInt(key, fallback);

        public void SetInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }
    }
}
