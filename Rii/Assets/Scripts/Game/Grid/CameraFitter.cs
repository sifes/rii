using Rii.Game.UI;
using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Grid
{
    /// <summary>
    /// Тримає все поле між панелями інтерфейсу за будь-якого співвідношення сторін вікна.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFitter : MonoBehaviour
    {
        // Проміжок між полем і панелями, у пікселях макета.
        private const float Gap = 2f;

        private Camera _camera;
        private GridMap _grid;
        private float _fittedAspect;

        public void Init(GridMap grid)
        {
            _camera = GetComponent<Camera>();
            _grid = grid;
            Fit();
        }

        private void LateUpdate()
        {
            if (_grid != null && !Mathf.Approximately(_camera.aspect, _fittedAspect))
                Fit();
        }

        private void Fit()
        {
            // Вікно в пікселях макета: одна сторона збігається з макетом, друга не менша за неї.
            var aspect = _camera.aspect;
            var scale = HudLayout.ScaleFor(aspect, 1f);
            var width = aspect / scale;
            var height = 1f / scale;

            var freeWidth = width - HudLayout.SidePanel - 2f * Gap;
            var freeHeight = height - HudLayout.TopBar - HudLayout.BottomBar - 2f * Gap;
            var cellSize = Mathf.Min(freeWidth / _grid.Width, freeHeight / _grid.Height);

            _camera.orthographic = true;
            _camera.orthographicSize = height * 0.5f / cellSize;

            // Панелі праворуч і знизу більші, тож середина поля лежить лівіше й вище середини вікна.
            var fieldX = -HudLayout.SidePanel * 0.5f / cellSize;
            var fieldY = (HudLayout.BottomBar - HudLayout.TopBar) * 0.5f / cellSize;
            transform.position = new Vector3(
                (_grid.Width - 1) * 0.5f - fieldX,
                (_grid.Height - 1) * 0.5f - fieldY,
                transform.position.z);

            _fittedAspect = aspect;
        }
    }
}
