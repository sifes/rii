namespace Rii.Session
{
    /// <summary>Сховище налаштувань, яке переживає закриття гри.</summary>
    public interface ISettingsStore
    {
        float GetFloat(string key, float fallback);
        void SetFloat(string key, float value);
        int GetInt(string key, int fallback);
        void SetInt(string key, int value);
    }
}
