using System;
using System.Collections.Generic;
using System.Linq;
using Rii.Audio;
using Rii.Game.Audio;
using Rii.Game.Visual;
using Rii.Session;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rii.Game.UI
{
    public enum MenuPage
    {
        Home,
        Levels,
        Settings,
        Authors,
    }

    /// <summary>
    /// Корінь сцени MainMenu: будує екрани за макетом docs/mockups/etap-2.pen
    /// і показує рівно один із них.
    /// </summary>
    public sealed class MainMenu : MonoBehaviour
    {
        public const string SceneName = "MainMenu";

        private const float HomeLeft = 96f;
        private const float HomeButtonWidth = 320f;
        private const float HomeButtonHeight = 52f;
        private const float HomeButtonStep = 64f;
        private const float HomeButtonsTop = 332f;

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);

        [SerializeField] private UiTheme theme;
        [SerializeField] private LevelEntry[] levels;
        [Tooltip("Без банку звуків меню працює, але мовчить")]
        [SerializeField] private SoundBank sounds;

        private readonly Dictionary<MenuPage, GameObject> _pages = new Dictionary<MenuPage, GameObject>();
        private UiFactory _ui;
        private ShapeFactory _shapes;

        /// <summary>null, якщо банку звуків не задано.</summary>
        public SoundPlayer Sounds { get; private set; }

        public MenuPage Page { get; private set; }

        public UiButton PlayButton { get; private set; }
        public UiButton SettingsButton { get; private set; }
        public UiButton AuthorsButton { get; private set; }
        public UiButton ExitButton { get; private set; }

        public LevelSelectPanel LevelSelect { get; private set; }
        public SettingsPanel Settings { get; private set; }
        public AuthorsPanel Authors { get; private set; }

        private void Awake()
        {
            var camera = Camera.main;
            if (theme == null || camera == null || levels == null || !levels.Any(level => level.IsPlayable))
            {
                Debug.LogError("MainMenu: немає теми, камери або готового рівня. Зберіть сцену через меню Rii → Зібрати сцени.", this);
                enabled = false;
                return;
            }

            _ui = new UiFactory(theme);
            _shapes = new ShapeFactory();
            var settings = new GameSettings(new PlayerPrefsStore());

            var canvas = _ui.Group(transform, "Canvas").gameObject.AddComponent<UiCanvas>();
            canvas.Init(camera);
            var root = canvas.transform;

            BuildHome(AddPage(root, MenuPage.Home));
            LevelSelect = AddPanel<LevelSelectPanel>(root, MenuPage.Levels, 96f, 56f, 1088f, 560f);
            LevelSelect.Init(_ui, levels, settings, ShowHome, level => SceneManager.LoadScene(level.Scene));
            Settings = AddPanel<SettingsPanel>(root, MenuPage.Settings, 320f, 120f, SettingsPanel.Width, SettingsPanel.Height);
            Settings.Init(_ui, settings, ShowHome);
            Authors = AddPanel<AuthorsPanel>(root, MenuPage.Authors, 260f, 120f, 760f, 380f);
            Authors.Init(_ui, ShowHome);

            if (sounds != null)
            {
                Sounds = gameObject.AddComponent<SoundPlayer>();
                Sounds.Init(sounds, settings, sounds.MenuMusic);
                _ui.Clicked += () => Sounds.Play(SoundId.Click);
            }

            ShowHome();
        }

        private void OnDestroy()
        {
            _ui?.Dispose();
            _shapes?.Dispose();
        }

        private void Show(MenuPage page)
        {
            Page = page;
            foreach (var pair in _pages)
                pair.Value.SetActive(pair.Key == page);
        }

        private void ShowHome() => Show(MenuPage.Home);

        private Transform AddPage(Transform root, MenuPage page)
        {
            var rect = _ui.Group(root, page.ToString()).Stretch();
            _pages.Add(page, rect.gameObject);
            return rect;
        }

        // Координати — з макета 1280×720, який стоїть посередині вікна.
        private T AddPanel<T>(Transform root, MenuPage page, float x, float y, float width, float height)
            where T : Component
        {
            var frame = _ui.Group(AddPage(root, page), "Frame")
                .Place(Vector2.one * 0.5f, 0f, 0f, HudLayout.ReferenceWidth, HudLayout.ReferenceHeight);
            return _ui.Group(frame, "Panel").Place(TopLeft, x, y, width, height).gameObject.AddComponent<T>();
        }

        private void BuildHome(Transform page)
        {
            _ui.Group(page, "Backdrop").Stretch().gameObject.AddComponent<MenuBackdrop>().Init(_ui, _shapes);

            var column = _ui.Group(page, "Column")
                .Place(new Vector2(0f, 0.5f), HomeLeft, 0f, 420f, HudLayout.ReferenceHeight);
            _ui.Label(column, "Title", "Рій", 122f, Palette.Text, true).PlaceRow(128f, 150f);
            _ui.Label(column, "Subtitle", "Захисти Ядро від Рою, що вчиться", 19f, Palette.TextMuted).PlaceRow(268f, 26f);

            PlayButton = AddHomeButton(column, 0, "Грати", () => Show(MenuPage.Levels), ButtonStyle.Primary);
            SettingsButton = AddHomeButton(column, 1, "Налаштування", () => Show(MenuPage.Settings));
            AuthorsButton = AddHomeButton(column, 2, "Автори", () => Show(MenuPage.Authors));
            ExitButton = AddHomeButton(column, 3, "Вихід", Exit);
        }

        private UiButton AddHomeButton(Transform column, int index, string text, Action onClick,
            ButtonStyle style = ButtonStyle.Normal) =>
            _ui.Button(column, "Button" + (index + 1), text, 19f, onClick, style)
                .Place(TopLeft, 0f, HomeButtonsTop + index * HomeButtonStep, HomeButtonWidth, HomeButtonHeight);

        private static void Exit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
