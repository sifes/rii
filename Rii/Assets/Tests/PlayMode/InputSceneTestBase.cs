using System.Collections;
using NUnit.Framework;
using Rii.Grid;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Rii.Tests.PlayMode
{
    /// <summary>
    /// Рівень 1 із віртуальними мишею та клавіатурою: тест натискає те саме, що й гравець.
    /// Справжні пристрої під час тесту відключено.
    /// </summary>
    public abstract class InputSceneTestBase : Level1TestBase
    {
        private readonly InputTestFixture _input = new InputTestFixture();

        protected Mouse _mouse;
        protected Keyboard _keyboard;

        protected override TowerKind? InitialTower => null;

        // Пристрої потрібні до завантаження сцени: її інтерфейс під'єднується до них одразу.
        protected override void BeforeLoad()
        {
            _input.Setup();
            _mouse = InputSystem.AddDevice<Mouse>();
            _keyboard = InputSystem.AddDevice<Keyboard>();
        }

        [TearDown]
        public void RemoveDevices()
        {
            // Інтерфейс відпускає пристрої раніше, ніж їх прибере тест.
            var events = Object.FindFirstObjectByType<EventSystem>();
            if (events != null)
                events.gameObject.SetActive(false);
            _input.TearDown();
        }

        /// <summary>Натискає й відпускає кнопку; кожна дія триває один кадр.</summary>
        protected IEnumerator Press(ButtonControl button)
        {
            _input.Press(button, queueEventOnly: true);
            yield return null;
            _input.Release(button, queueEventOnly: true);
            yield return null;
        }

        protected IEnumerator PointAt(Vector2Int cell) =>
            PointAtScreen(_camera.WorldToScreenPoint(CellMath.CellCenter(cell)));

        /// <summary>Наводить курсор на середину елемента інтерфейсу.</summary>
        protected IEnumerator PointAt(Component element) => PointAtScreen(ScreenCenterOf(element));

        protected IEnumerator PointAtScreen(Vector2 point)
        {
            _input.Set(_mouse.position, point, queueEventOnly: true);
            yield return null;
        }

        protected IEnumerator Click(Component element)
        {
            yield return PointAt(element);
            yield return Press(_mouse.leftButton);
        }

        protected Vector2 ScreenCenterOf(Component element)
        {
            var rect = (RectTransform)element.transform;
            return _camera.WorldToScreenPoint(rect.TransformPoint(rect.rect.center));
        }

        protected IEnumerator ClickCell(Vector2Int cell)
        {
            yield return PointAt(cell);
            yield return Press(_mouse.leftButton);
        }
    }
}
