using System;
using System.Linq;
using System.Reflection;
using Rii.Game.Audio;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace Rii.EditorTools
{
    /// <summary>
    /// Створює Audio Mixer із групами Music та Effects і відкритими параметрами гучності.
    /// Публічного API для цього в Unity немає, тому методи редактора викликаємо через рефлексію.
    /// Наявний мікшер не чіпає.
    /// </summary>
    internal static class MixerBuilder
    {
        private const BindingFlags Members =
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;

        public static AudioMixer LoadOrCreate(string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<AudioMixer>(path);
            if (existing != null)
                return existing;

            var controller = Call(EditorType("AudioMixerController"), null, "CreateMixerControllerAtPath", path);
            var master = controller.GetType().GetProperty("masterGroup", Members).GetValue(controller);
            AddGroup(controller, master, "Music", SoundBank.MusicParameter);
            AddGroup(controller, master, "Effects", SoundBank.EffectsParameter);

            EditorUtility.SetDirty((UnityEngine.Object)controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(path);
            return AssetDatabase.LoadAssetAtPath<AudioMixer>(path);
        }

        public static AudioMixerGroup Group(AudioMixer mixer, string name) =>
            mixer.FindMatchingGroups("Master/" + name).Single();

        private static void AddGroup(object controller, object master, string name, string parameter)
        {
            var group = Call(controller.GetType(), controller, "CreateNewGroup", name, false);
            Call(controller.GetType(), controller, "AddChildToParent", group, master);

            var volume = Call(group.GetType(), group, "GetGUIDForVolume");
            var path = Activator.CreateInstance(EditorType("AudioGroupParameterPath"), Members, null,
                new[] { group, volume }, null);
            Call(controller.GetType(), controller, "AddExposedParameter", path);

            // Щойно відкритий параметр має типову назву; ExposedAudioParameter — структура, тож міняємо копію в масиві.
            var property = controller.GetType().GetProperty("exposedParameters", Members);
            var parameters = (Array)property.GetValue(controller);
            for (var i = 0; i < parameters.Length; i++)
            {
                var item = parameters.GetValue(i);
                if (!item.GetType().GetField("guid", Members).GetValue(item).Equals(volume))
                    continue;
                item.GetType().GetField("name", Members).SetValue(item, parameter);
                parameters.SetValue(item, i);
            }
            property.SetValue(controller, parameters);
        }

        private static Type EditorType(string name) =>
            typeof(Editor).Assembly.GetType("UnityEditor.Audio." + name, throwOnError: true);

        private static object Call(Type type, object target, string method, params object[] arguments)
        {
            var found = type.GetMethods(Members)
                .FirstOrDefault(item => item.Name == method && item.GetParameters().Length == arguments.Length);
            if (found == null)
                throw new MissingMethodException(type.FullName, method);
            return found.Invoke(target, arguments);
        }
    }
}
