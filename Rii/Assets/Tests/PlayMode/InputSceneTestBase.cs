using System.Collections;
using NUnit.Framework;
using Rii.Grid;
using UnityEngine;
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

        [SetUp]
        public void AddDevices()
        {
            _input.Setup();
            _mouse = InputSystem.AddDevice<Mouse>();
            _keyboard = InputSystem.AddDevice<Keyboard>();
        }

        [TearDown]
        public void RemoveDevices() => _input.TearDown();

        /// <summary>Натискає й відпускає кнопку; кожна дія триває один кадр.</summary>
        protected IEnumerator Press(ButtonControl button)
        {
            _input.Press(button, queueEventOnly: true);
            yield return null;
            _input.Release(button, queueEventOnly: true);
            yield return null;
        }

        protected IEnumerator PointAt(Vector2Int cell)
        {
            Vector2 screen = _camera.WorldToScreenPoint(CellMath.CellCenter(cell));
            _input.Set(_mouse.position, screen, queueEventOnly: true);
            yield return null;
        }

        protected IEnumerator ClickCell(Vector2Int cell)
        {
            yield return PointAt(cell);
            yield return Press(_mouse.leftButton);
        }
    }
}
