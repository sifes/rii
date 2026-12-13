using Rii.Grid;
using UnityEngine;

namespace Rii.Game.Grid
{
    /// <summary>
    /// Тримає все поле в кадрі за будь-якого співвідношення сторін вікна
    /// й лишає поля під HUD: зверху — смуга статусу, знизу — магазин веж.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFitter : MonoBehaviour
    {
        // Поля навколо сітки, у клітинках. Остаточно їх задасть макет HUD на етапі 2.
        private const float MarginLeft = 1f;
        private const float MarginRight = 1f;
        private const float MarginTop = 1.5f;
        private const float MarginBottom = 2f;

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
            var viewWidth = _grid.Width + MarginLeft + MarginRight;
            var viewHeight = _grid.Height + MarginTop + MarginBottom;

            _camera.orthographic = true;
            _camera.orthographicSize = Mathf.Max(viewHeight * 0.5f, viewWidth * 0.5f / _camera.aspect);

            var centerX = (_grid.Width - 1) * 0.5f + (MarginRight - MarginLeft) * 0.5f;
            var centerY = (_grid.Height - 1) * 0.5f + (MarginTop - MarginBottom) * 0.5f;
            transform.position = new Vector3(centerX, centerY, transform.position.z);

            _fittedAspect = _camera.aspect;
        }
    }
}
