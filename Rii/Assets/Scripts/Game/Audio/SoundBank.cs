using System;
using System.Collections.Generic;
using Rii.Audio;
using UnityEngine;
using UnityEngine.Audio;

namespace Rii.Game.Audio
{
    /// <summary>Усі звуки гри, музика й мікшер. Збирає меню «Rii → Під'єднати звук і графіку».</summary>
    public sealed class SoundBank : ScriptableObject
    {
        public const string MusicParameter = "MusicVolume";
        public const string EffectsParameter = "EffectsVolume";

        [Serializable]
        public sealed class Entry
        {
            public SoundId id;
            public AudioClip clip;
            [Range(0, 1)] public float volume = 1f;
        }

        [SerializeField] private AudioMixerGroup musicGroup;
        [SerializeField] private AudioMixerGroup effectsGroup;

        [Header("Музика")]
        [SerializeField] private AudioClip menuMusic;
        [SerializeField] private AudioClip gameMusic;
        [SerializeField, Range(0, 1)] private float musicVolume = 0.6f;
        [Tooltip("Темп треку в стані «Натиск»")]
        [SerializeField, Range(1, 1.5f)] private float pressingPitch = 1.08f;

        [Header("Ефекти")]
        [SerializeField] private Entry[] sounds = Array.Empty<Entry>();

        public AudioMixerGroup MusicGroup => musicGroup;
        public AudioMixerGroup EffectsGroup => effectsGroup;
        public AudioClip MenuMusic => menuMusic;
        public AudioClip GameMusic => gameMusic;
        public float MusicVolume => musicVolume;
        public float PressingPitch => pressingPitch;
        public IReadOnlyList<Entry> Sounds => sounds;

        /// <returns>null, якщо такого звуку в банку немає.</returns>
        public Entry Find(SoundId id)
        {
            foreach (var entry in sounds)
            {
                if (entry.id == id && entry.clip != null)
                    return entry;
            }
            return null;
        }
    }
}
