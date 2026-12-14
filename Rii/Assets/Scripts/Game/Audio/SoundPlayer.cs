using System;
using Rii.Audio;
using Rii.Session;
using UnityEngine;

namespace Rii.Game.Audio
{
    /// <summary>
    /// Грає музику й ефекти сцени. Голосів стала кількість: коли вони скінчилися,
    /// новий звук забирає голос у найдавнішого. Гучність бере з налаштувань.
    /// </summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        public const int Voices = 12;
        public const float MinInterval = 0.06f;

        // За скільки секунд темп музики переходить до нового.
        private const float PitchSeconds = 2f;

        private readonly AudioSource[] _voices = new AudioSource[Voices];
        private readonly SoundLimiter _limiter = new SoundLimiter(MinInterval);

        private SoundBank _bank;
        private GameSettings _settings;
        private AudioSource _music;
        private float _effectsVolume;
        private int _nextVoice;

        /// <summary>Звук пішов у голос.</summary>
        public event Action<SoundId> Played;

        public AudioClip MusicClip => _music.clip;
        public float MusicPitch => _music.pitch;
        public bool IsMusicMuted => _music.mute;

        /// <summary>Темп, до якого плавно йде музика.</summary>
        public float TargetPitch { get; set; } = 1f;

        public void Init(SoundBank bank, GameSettings settings, AudioClip music)
        {
            _bank = bank;
            _settings = settings;
            for (var i = 0; i < Voices; i++)
            {
                _voices[i] = gameObject.AddComponent<AudioSource>();
                _voices[i].playOnAwake = false;
                _voices[i].outputAudioMixerGroup = bank.EffectsGroup;
            }

            _music = gameObject.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.outputAudioMixerGroup = bank.MusicGroup;
            _music.loop = true;
            _music.volume = bank.MusicVolume;
            _music.clip = music;

            _effectsVolume = settings.EffectsVolume;
            _settings.Changed += OnSettingsChanged;
        }

        /// <returns>false, якщо такий звук щойно лунав або його немає.</returns>
        public bool Play(SoundId sound)
        {
            var entry = _bank.Find(sound);
            if (entry == null || !_limiter.TryPlay(sound, Time.unscaledTime))
                return false;

            var voice = _voices[_nextVoice];
            _nextVoice = (_nextVoice + 1) % Voices;
            voice.clip = entry.clip;
            voice.volume = entry.volume;
            voice.Play();
            Played?.Invoke(sound);
            return true;
        }

        // Не в Init: мікшер забуває значення, задані до першого кадру сцени.
        private void Start()
        {
            if (_bank == null)
                return;

            ApplyVolume();
            _music.Play();
        }

        private void Update()
        {
            if (_bank != null)
                _music.pitch = Mathf.MoveTowards(_music.pitch, TargetPitch,
                    (_bank.PressingPitch - 1f) / PitchSeconds * Time.unscaledDeltaTime);
        }

        private void OnDestroy()
        {
            if (_settings != null)
                _settings.Changed -= OnSettingsChanged;
        }

        private void OnSettingsChanged()
        {
            ApplyVolume();
            // Гучність ефектів підбирають на слух, тому повзунок озвучує сам себе.
            if (!Mathf.Approximately(_effectsVolume, _settings.EffectsVolume))
                Play(SoundId.Click);
            _effectsVolume = _settings.EffectsVolume;
        }

        private void ApplyVolume()
        {
            SetVolume(_bank.MusicGroup, SoundBank.MusicParameter, _settings.MusicVolume);
            SetVolume(_bank.EffectsGroup, SoundBank.EffectsParameter, _settings.EffectsVolume);

            // Мікшер на −80 дБ ледь чутний, а нуль має бути тишею.
            _music.mute = _settings.MusicVolume <= 0f;
            foreach (var voice in _voices)
                voice.mute = _settings.EffectsVolume <= 0f;
        }

        private static void SetVolume(UnityEngine.Audio.AudioMixerGroup group, string parameter, float volume)
        {
            if (group != null && !group.audioMixer.SetFloat(parameter, VolumeCurve.ToDecibels(volume)))
                Debug.LogError($"У мікшері немає параметра {parameter}. Збери звук через меню Rii.");
        }
    }
}
