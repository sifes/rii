using System;
using System.Linq;
using Rii.Game;
using Rii.Game.Config;
using Rii.Game.UI;
using Rii.Game.Visual;
using Rii.Waves;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Rii.EditorTools
{
    /// <summary>
    /// Меню «Rii → Зібрати сцену прототипу». Створює відсутні ассети даних з числами GDD
    /// (наявні не чіпає, щоб не втратити підкручений баланс) і щоразу заново збирає
    /// сцену Level1_Gateway. Сцену руками не редагуємо.
    /// </summary>
    public static class PrototypeSceneBuilder
    {
        private const string DataFolder = "Assets/Data";
        private const string ScenesFolder = "Assets/Scenes";
        private const string ScenePath = ScenesFolder + "/Level1_Gateway.unity";
        private const string LevelAssetPath = DataFolder + "/Level1_Gateway.asset";
        private const string TowerAssetPrefix = DataFolder + "/Tower_";
        private const string EnemyAssetPrefix = DataFolder + "/Enemy_";
        private const string WavesAssetPath = DataFolder + "/Waves_Level1.asset";
        private const string TemplateScenePath = ScenesFolder + "/SampleScene.unity";

        // Порядок магазину й клавіш 1–4.
        private static readonly TowerKind[] Towers = { TowerKind.Laser, TowerKind.Impulse, TowerKind.Lag, TowerKind.Miner };

        private static readonly EnemyKind[] Enemies =
            { EnemyKind.Bit, EnemyKind.Jumper, EnemyKind.Shield, EnemyKind.Swarm, EnemyKind.Boss };

        // Запас навколо поля, щоб його було видно в редакторі; у грі кадр припасовує CameraFitter.
        private const float CameraMargin = 1.5f;

        [MenuItem("Rii/Зібрати сцену прототипу")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EnsureFolder(DataFolder);
            EnsureFolder(ScenesFolder);

            // Спершу нова сцена, потім ассет: NewScene вивантажує вже завантажені ассети,
            // і посилання на них збереглося б у сцені порожнім.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var level = LoadOrCreate(LevelAssetPath, ScriptableObject.CreateInstance<LevelConfig>);
            var towers = Towers
                .Select(kind => LoadOrCreate(TowerAssetPrefix + kind + ".asset", () => TowerConfig.CreateDefault(kind)))
                .ToArray();
            var enemies = Enemies
                .Select(kind => LoadOrCreate(EnemyAssetPrefix + kind + ".asset", () => EnemyConfig.CreateDefault(kind)))
                .ToArray();
            var waves = LoadOrCreate(WavesAssetPath, ScriptableObject.CreateInstance<WaveConfig>);
            var theme = UiAssetsBuilder.LoadOrBuild();

            CreateCamera(level);
            CreateGlobalLight();
            CreateSession(level, waves, towers, enemies, theme);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            DeleteTemplateScene();

            Debug.Log($"Rii: сцену прототипу зібрано — {ScenePath}");
        }

        private static void CreateCamera(LevelConfig level)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.position = new Vector3((level.Width - 1) * 0.5f, (level.Height - 1) * 0.5f, -10f);

            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = level.Height * 0.5f + CameraMargin;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Palette.Background;

            go.AddComponent<UniversalAdditionalCameraData>();
            go.AddComponent<AudioListener>();
        }

        private static void CreateGlobalLight()
        {
            var go = new GameObject("Global Light 2D");
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
        }

        private static void CreateSession(LevelConfig level, WaveConfig waves, TowerConfig[] towers,
            EnemyConfig[] enemies, UiTheme theme)
        {
            var go = new GameObject("GameSession");
            var session = go.AddComponent<GameSession>();

            var serialized = new SerializedObject(session);
            Connect(serialized, "level", level);
            Connect(serialized, "waves", waves);
            ConnectAll(serialized, "towers", towers);
            ConnectAll(serialized, "enemies", enemies);
            Connect(serialized, "theme", theme);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Connect(SerializedObject target, string field, Object asset) =>
            Connect(target.FindProperty(field), asset);

        private static void ConnectAll(SerializedObject target, string field, Object[] assets)
        {
            var array = target.FindProperty(field);
            array.arraySize = assets.Length;
            for (var i = 0; i < assets.Length; i++)
                Connect(array.GetArrayElementAtIndex(i), assets[i]);
        }

        private static void Connect(SerializedProperty property, Object asset)
        {
            property.objectReferenceValue = asset;
            if (property.objectReferenceValue == null)
                Debug.LogError($"Rii: не вдалося під'єднати «{property.propertyPath}» до GameSession.");
        }

        private static T LoadOrCreate<T>(string path, Func<T> create) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
                return existing;

            var created = create();
            AssetDatabase.CreateAsset(created, path);
            AssetDatabase.SaveAssets();
            return created;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            var slash = path.LastIndexOf('/');
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }

        private static void DeleteTemplateScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplateScenePath) != null)
                AssetDatabase.DeleteAsset(TemplateScenePath);
        }
    }
}
