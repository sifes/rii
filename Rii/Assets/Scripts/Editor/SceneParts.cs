using System;
using Rii.Game.Visual;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace Rii.EditorTools
{
    /// <summary>Спільні кроки збирання сцен: камера, ассети даних, посилання на них.</summary>
    internal static class SceneParts
    {
        public static void CreateCamera(Vector2 center, float halfHeight)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.position = new Vector3(center.x, center.y, -10f);

            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = halfHeight;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Background;

            go.AddComponent<UniversalAdditionalCameraData>();
            go.AddComponent<AudioListener>();
        }

        public static void ConnectAll(SerializedProperty array, Object[] assets)
        {
            array.arraySize = assets.Length;
            for (var i = 0; i < assets.Length; i++)
                Connect(array.GetArrayElementAtIndex(i), assets[i]);
        }

        public static void Connect(SerializedProperty property, Object asset)
        {
            property.objectReferenceValue = asset;
            if (property.objectReferenceValue == null)
                Debug.LogError($"Rii: не вдалося під'єднати «{property.propertyPath}» у сцені.");
        }

        /// <summary>Наявний ассет не чіпає, щоб не втратити підкручений баланс.</summary>
        public static T LoadOrCreate<T>(string path, Func<T> create) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
                return existing;

            var created = create();
            AssetDatabase.CreateAsset(created, path);
            AssetDatabase.SaveAssets();
            return created;
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            var slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }
}
