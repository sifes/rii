using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Rii.Tests.PlayMode
{
    /// <summary>
    /// Віртуальні миша й клавіатура: тест натискає те саме, що й гравець.
    /// Справжні пристрої під час тесту відключено. Кожна дія триває один кадр.
    /// </summary>
    public sealed class TestInput
    {
        private readonly InputTestFixture _fixture = new InputTestFixture();

        public Mouse Mouse { get; private set; }
        public Keyboard Keyboard { get; private set; }

        /// <summary>Викликати до завантаження сцени: її інтерфейс під'єднується до пристроїв одразу.</summary>
        public void SetUp()
        {
            _fixture.Setup();
            Mouse = InputSystem.AddDevice<Mouse>();
            Keyboard = InputSystem.AddDevice<Keyboard>();
        }

        public void TearDown()
        {
            // Інтерфейс відпускає пристрої раніше, ніж їх прибере тест.
            var events = Object.FindFirstObjectByType<EventSystem>();
            if (events != null)
                events.gameObject.SetActive(false);
            _fixture.TearDown();
        }

        public IEnumerator Press(ButtonControl button)
        {
            _fixture.Press(button, queueEventOnly: true);
            yield return null;
            _fixture.Release(button, queueEventOnly: true);
            yield return null;
        }

        public IEnumerator PointAt(Vector2 screenPoint)
        {
            _fixture.Set(Mouse.position, screenPoint, queueEventOnly: true);
            yield return null;
        }

        /// <summary>Клацає по елементу інтерфейсу; across — де саме по ширині, від 0 до 1.</summary>
        public IEnumerator Click(Component element, float across = 0.5f)
        {
            yield return PointAt(ScreenPointOf(element, across));
            yield return Press(Mouse.leftButton);
        }

        public static Vector2 ScreenPointOf(Component element, float across = 0.5f)
        {
            var rect = (RectTransform)element.transform;
            var point = new Vector2(Mathf.Lerp(rect.rect.xMin, rect.rect.xMax, across), rect.rect.center.y);
            return Camera.main.WorldToScreenPoint(rect.TransformPoint(point));
        }
    }
}
