using System.IO;
using System.Linq;
using Rii.Game;
using Rii.Game.Audio;
using Rii.Game.Config;
using Rii.Game.UI;
using Rii.Waves;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Rii.EditorTools
{
    /// <summary>
    /// Меню «Rii → Зібрати сцени». Створює відсутні ассети даних з числами GDD
    /// (наявні не чіпає, щоб не втратити підкручений баланс) і щоразу заново збирає
    /// сцени MainMenu і Level1_Gateway. Сцени руками не редагуємо.
    /// </summary>
    public static class PrototypeSceneBuilder
    {
        private const string DataFolder = "Assets/Data";
        private const string ScenesFolder = "Assets/Scenes";
        private const string MenuScenePath = ScenesFolder + "/" + MainMenu.SceneName + ".unity";
        private const string LevelScenePath = ScenesFolder + "/Level1_Gateway.unity";
        private const string LevelAssetPath = DataFolder + "/Level1_Gateway.asset";
        private const string TowerAssetPrefix = DataFolder + "/Tower_";
        private const string EnemyAssetPrefix = DataFolder + "/Enemy_";
        private const string WavesAssetPath = DataFolder + "/Waves_Level1.asset";
        private const string DirectorAssetPath = DataFolder + "/Director.asset";
        private const string VolumeAssetPath = DataFolder + "/Volume_Level1.asset";
        private const string TemplateScenePath = ScenesFolder + "/SampleScene.unity";

        // Порядок магазину й клавіш 1–4.
        private static readonly TowerKind[] Towers = { TowerKind.Laser, TowerKind.Impulse, TowerKind.Lag, TowerKind.Miner };

        private static readonly EnemyKind[] Enemies =
            { EnemyKind.Bit, EnemyKind.Jumper, EnemyKind.Shield, EnemyKind.Swarm, EnemyKind.Boss };

        // Запас навколо поля, щоб його було видно в редакторі; у грі кадр припасовує CameraFitter.
        private const float CameraMargin = 1.5f;

        // Рівні з GDD. Сцену має лише перший, решта в меню стоїть із написом «Скоро».
        private static readonly string[] LevelTitles = { "Шлюз", "Розвилка", "Серце мережі" };

        [MenuItem("Rii/Зібрати сцени")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            SceneParts.EnsureFolder(DataFolder);
            SceneParts.EnsureFolder(ScenesFolder);

            BuildLevel();
            BuildMenu();
            // Перша сцена списку відкривається на старті гри.
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MenuScenePath, true),
                new EditorBuildSettingsScene(LevelScenePath, true),
            };
            DeleteTemplateScene();

            Debug.Log($"Rii: сцени зібрано — {MenuScenePath}, {LevelScenePath}");
        }

        private static void BuildLevel()
        {
            // Спершу нова сцена, потім ассети: NewScene вивантажує вже завантажені,
            // і посилання на них збереглося б у сцені порожнім.
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var level = LoadLevel();
            var towers = Towers
                .Select(kind => SceneParts.LoadOrCreate(TowerAssetPrefix + kind + ".asset", () => TowerConfig.CreateDefault(kind)))
                .ToArray();
            var enemies = Enemies
                .Select(kind => SceneParts.LoadOrCreate(EnemyAssetPrefix + kind + ".asset", () => EnemyConfig.CreateDefault(kind)))
                .ToArray();
            ArtLinker.LinkSprites();

            SceneParts.CreateCamera(new Vector2(level.Width - 1, level.Height - 1) * 0.5f, level.Height * 0.5f + CameraMargin);
            CreateGlobalLight();
            BloomBuilder.AddToScene(VolumeAssetPath);
            CreateSession(level, LoadWaves(), LoadDirector(), towers, enemies, UiAssetsBuilder.LoadOrBuild(),
                ArtLinker.LinkSounds());
            EditorSceneManager.SaveScene(scene, LevelScenePath);
        }

        private static void BuildMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SceneParts.CreateCamera(Vector2.zero, 5f);

            var menu = new SerializedObject(new GameObject("MainMenu").AddComponent<MainMenu>());
            SceneParts.Connect(menu.FindProperty("theme"), UiAssetsBuilder.LoadOrBuild());
            SceneParts.Connect(menu.FindProperty("sounds"), ArtLinker.LinkSounds());
            var levels = menu.FindProperty("levels");
            levels.arraySize = LevelTitles.Length;
            for (var i = 0; i < LevelTitles.Length; i++)
                levels.GetArrayElementAtIndex(i).FindPropertyRelative("title").stringValue = LevelTitles[i];

            var gateway = levels.GetArrayElementAtIndex(0);
            gateway.FindPropertyRelative("scene").stringValue = Path.GetFileNameWithoutExtension(LevelScenePath);
            SceneParts.Connect(gateway.FindPropertyRelative("level"), LoadLevel());
            SceneParts.Connect(gateway.FindPropertyRelative("waves"), LoadWaves());
            menu.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene, MenuScenePath);
        }

        private static LevelConfig LoadLevel() =>
            SceneParts.LoadOrCreate(LevelAssetPath, ScriptableObject.CreateInstance<LevelConfig>);

        private static WaveConfig LoadWaves() =>
            SceneParts.LoadOrCreate(WavesAssetPath, ScriptableObject.CreateInstance<WaveConfig>);

        private static DirectorConfig LoadDirector() =>
            SceneParts.LoadOrCreate(DirectorAssetPath, ScriptableObject.CreateInstance<DirectorConfig>);

        private static void CreateGlobalLight()
        {
            var go = new GameObject("Global Light 2D");
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
        }

        private static void CreateSession(LevelConfig level, WaveConfig waves, DirectorConfig director,
            TowerConfig[] towers, EnemyConfig[] enemies, UiTheme theme, SoundBank sounds)
        {
            var go = new GameObject("GameSession");
            var session = go.AddComponent<GameSession>();

            var serialized = new SerializedObject(session);
            SceneParts.Connect(serialized.FindProperty("level"), level);
            SceneParts.Connect(serialized.FindProperty("waves"), waves);
            SceneParts.Connect(serialized.FindProperty("director"), director);
            SceneParts.ConnectAll(serialized.FindProperty("towers"), towers);
            SceneParts.ConnectAll(serialized.FindProperty("enemies"), enemies);
            SceneParts.Connect(serialized.FindProperty("theme"), theme);
            SceneParts.Connect(serialized.FindProperty("sounds"), sounds);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void DeleteTemplateScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplateScenePath) != null)
                AssetDatabase.DeleteAsset(TemplateScenePath);
        }
    }
}
