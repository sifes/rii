using Rii.Game;
using Rii.Game.Config;
using Rii.Game.Visual;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Rii.EditorTools
{
    /// <summary>
    /// Меню «Rii → Зібрати сцену прототипу». Створює відсутні ассети даних з числами GDD
    /// (наявні не чіпає, щоб не втратити підкручений баланс) і щоразу заново збирає
    /// сцену Level1_Gateway. На етапі 1 сцену руками не редагуємо.
    /// </summary>
    public static class PrototypeSceneBuilder
    {
        private const string DataFolder = "Assets/Data";
        private const string ScenesFolder = "Assets/Scenes";
        private const string ScenePath = ScenesFolder + "/Level1_Gateway.unity";
        private const string LevelAssetPath = DataFolder + "/Level1_Gateway.asset";
        private const string LaserAssetPath = DataFolder + "/Tower_Laser.asset";
        private const string BitAssetPath = DataFolder + "/Enemy_Bit.asset";
        private const string WavesAssetPath = DataFolder + "/Waves_Level1.asset";
        private const string TemplateScenePath = ScenesFolder + "/SampleScene.unity";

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
            var level = LoadOrCreate<LevelConfig>(LevelAssetPath);
            var laser = LoadOrCreate<TowerConfig>(LaserAssetPath);
            var bit = LoadOrCreate<EnemyConfig>(BitAssetPath);
            var waves = LoadOrCreate<WaveConfig>(WavesAssetPath);

            CreateCamera(level);
            CreateGlobalLight();
            CreateSession(level, waves, laser, bit);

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

        private static void CreateSession(LevelConfig level, WaveConfig waves, TowerConfig laser, EnemyConfig bit)
        {
            var go = new GameObject("GameSession");
            var session = go.AddComponent<GameSession>();

            var serialized = new SerializedObject(session);
            Connect(serialized, "level", level);
            Connect(serialized, "waves", waves);
            Connect(serialized, "laser", laser);
            Connect(serialized, "bit", bit);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Connect(SerializedObject target, string field, Object asset)
        {
            var property = target.FindProperty(field);
            property.objectReferenceValue = asset;
            if (property.objectReferenceValue == null)
                Debug.LogError($"Rii: не вдалося під'єднати «{field}» до GameSession.");
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
                return existing;

            var created = ScriptableObject.CreateInstance<T>();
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
