using System.Collections;
using NUnit.Framework;
using Rii.Grid;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Rii.Tests.PlayMode
{
    /// <summary>Рівень 1 із віртуальними мишею та клавіатурою.</summary>
    public abstract class InputSceneTestBase : Level1TestBase
    {
        private readonly TestInput _input = new TestInput();

        protected Mouse _mouse;
        protected Keyboard _keyboard;

        protected override TowerKind? InitialTower => null;

        protected override void BeforeLoad()
        {
            _input.SetUp();
            _mouse = _input.Mouse;
            _keyboard = _input.Keyboard;
        }

        [TearDown]
        public void RemoveDevices() => _input.TearDown();

        protected IEnumerator Press(ButtonControl button) => _input.Press(button);

        protected IEnumerator PointAt(Vector2Int cell) =>
            _input.PointAt(_camera.WorldToScreenPoint(CellMath.CellCenter(cell)));

        protected IEnumerator Click(Component element) => _input.Click(element);

        protected IEnumerator ClickCell(Vector2Int cell)
        {
            yield return PointAt(cell);
            yield return Press(_mouse.leftButton);
        }
    }
}
