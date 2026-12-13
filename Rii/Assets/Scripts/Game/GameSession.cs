using Rii.Game.Config;
using Rii.Game.Grid;
using Rii.Game.Visual;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game
{
    /// <summary>
    /// Корінь композиції сцени: створює логіку рівня й під'єднує до неї подання.
    /// Перезавантаження домену при вході в Play mode вимкнено, тому стан гри живе
    /// лише в екземплярах, а не в статичних полях.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] private LevelConfig level;

        private ShapeFactory _shapes;

        public LevelConfig Level => level;
        public GridMap Grid { get; private set; }
        public GridView GridView { get; private set; }

        private void Awake()
        {
            if (level == null)
            {
                Debug.LogError("GameSession: не задано LevelConfig. Зберіть сцену через меню Rii → Зібрати сцену прототипу.", this);
                enabled = false;
                return;
            }

            var camera = Camera.main;
            if (camera == null)
            {
                Debug.LogError("GameSession: у сцені немає камери з тегом MainCamera.", this);
                enabled = false;
                return;
            }

            Grid = new GridMap(level.Width, level.Height, level.Entrance, level.Core);
            _shapes = new ShapeFactory();

            GridView = CreateChild<GridView>("Grid");
            GridView.Build(Grid, _shapes);

            CreateChild<CellHighlighter>("CellHighlighter").Init(Grid, camera, _shapes);

            var fitter = camera.GetComponent<CameraFitter>();
            if (fitter == null)
                fitter = camera.gameObject.AddComponent<CameraFitter>();
            fitter.Init(Grid);
        }

        private void OnDestroy()
        {
            _shapes?.Dispose();
        }

        private T CreateChild<T>(string childName) where T : Component
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
