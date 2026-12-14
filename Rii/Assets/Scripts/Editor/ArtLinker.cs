using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Rii.Audio;
using Rii.Game.Audio;
using Rii.Game.Config;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Rii.EditorTools
{
    /// <summary>
    /// Меню «Rii → Під'єднати звук і графіку». Файл геймдизайнера з Art/Audio чи Art/Sprites знаходить за назвою
    /// (Laser.wav, GameMusic.ogg, Tower_Laser.png, Enemy_Bit.png). Чого немає, те лишається тимчасовим.
    /// </summary>
    public static class ArtLinker
    {
        private const string BankPath = "Assets/Data/SoundBank.asset";
        private const string AudioFolder = "Assets/Audio";
        private const string MixerPath = AudioFolder + "/Mixer.mixer";
        private const string TemporaryFolder = AudioFolder + "/Temp";
        private const string ArtAudioFolder = "Assets/Art/Audio";
        private const string ArtSpritesFolder = "Assets/Art/Sprites";

        // Найчастіші звуки тихіші, щоб не перекривати музику.
        private static readonly Dictionary<SoundId, float> Volumes = new Dictionary<SoundId, float>
        {
            [SoundId.Laser] = 0.22f,
            [SoundId.Impulse] = 0.55f,
            [SoundId.Lag] = 0.35f,
            [SoundId.Miner] = 0.3f,
            [SoundId.EnemyDown] = 0.4f,
            [SoundId.Click] = 0.5f,
        };

        [MenuItem("Rii/Під'єднати звук і графіку")]
        public static void Link()
        {
            LinkSounds();
            LinkSprites();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Записує тимчасові звуки заново. Потрібно, лише коли змінився їхній код.</summary>
        [MenuItem("Rii/Згенерувати тимчасові звуки")]
        public static void GenerateTemporary()
        {
            SceneParts.EnsureFolder(AudioFolder);
            SceneParts.EnsureFolder(TemporaryFolder);
            TemporarySounds.Generate((name, sound, peak) => sound.Save($"{TemporaryFolder}/{name}.wav", peak));
            AssetDatabase.Refresh();
            foreach (var name in new[] { TemporarySounds.MenuMusic, TemporarySounds.GameMusic })
                ImportAsMusic($"{TemporaryFolder}/{name}.wav");
        }

        public static SoundBank LinkSounds()
        {
            if (!File.Exists($"{TemporaryFolder}/{TemporarySounds.GameMusic}.wav"))
                GenerateTemporary();

            var mixer = MixerBuilder.LoadOrCreate(MixerPath);
            var bank = SceneParts.LoadOrCreate(BankPath, ScriptableObject.CreateInstance<SoundBank>);
            var serialized = new SerializedObject(bank);
            SceneParts.Connect(serialized.FindProperty("musicGroup"), MixerBuilder.Group(mixer, "Music"));
            SceneParts.Connect(serialized.FindProperty("effectsGroup"), MixerBuilder.Group(mixer, "Effects"));
            SceneParts.Connect(serialized.FindProperty("menuMusic"), FindClip(TemporarySounds.MenuMusic));
            SceneParts.Connect(serialized.FindProperty("gameMusic"), FindClip(TemporarySounds.GameMusic));

            // Гучність, яку підкрутили в інспекторі, лишається.
            var known = bank.Sounds.ToDictionary(entry => entry.id, entry => entry.volume);
            var ids = (SoundId[])Enum.GetValues(typeof(SoundId));
            var sounds = serialized.FindProperty("sounds");
            sounds.arraySize = ids.Length;
            for (var i = 0; i < ids.Length; i++)
            {
                var entry = sounds.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").intValue = (int)ids[i];
                SceneParts.Connect(entry.FindPropertyRelative("clip"), FindClip(ids[i].ToString()));
                entry.FindPropertyRelative("volume").floatValue =
                    known.TryGetValue(ids[i], out var volume) ? volume
                    : Volumes.TryGetValue(ids[i], out var standard) ? standard : 0.7f;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return bank;
        }

        public static void LinkSprites()
        {
            foreach (var config in LoadAll<TowerConfig>().Cast<Object>().Concat(LoadAll<EnemyConfig>()))
            {
                var path = FindArt(ArtSpritesFolder, config.name);
                if (path == null)
                    continue;

                ImportAsSprite(path);
                var serialized = new SerializedObject(config);
                SceneParts.Connect(serialized.FindProperty("sprite"), AssetDatabase.LoadAssetAtPath<Sprite>(path));
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static AudioClip FindClip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>(
            FindArt(ArtAudioFolder, name) ?? $"{TemporaryFolder}/{name}.wav");

        // Формат файлу може бути будь-яким, важлива лише назва.
        private static string FindArt(string folder, string name) => !Directory.Exists(folder)
            ? null
            : Directory.GetFiles(folder, name + ".*")
                .Where(path => !path.EndsWith(".meta"))
                .Select(path => path.Replace('\\', '/'))
                .FirstOrDefault();

        // Спрайт має займати рівно одну клітинку: розмір на полі задає код.
        private static void ImportAsSprite(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.GetSourceTextureWidthAndHeight(out var width, out var height);
            var size = Mathf.Max(width, height);
            if (importer.textureType == TextureImporterType.Sprite && Mathf.Approximately(importer.spritePixelsPerUnit, size))
                return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = size;
            importer.SaveAndReimport();
        }

        private static void ImportAsMusic(string path)
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.CompressedInMemory;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.6f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        private static IEnumerable<T> LoadAll<T>() where T : Object =>
            AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { "Assets/Data" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
    }
}
