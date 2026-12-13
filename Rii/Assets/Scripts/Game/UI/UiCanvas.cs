using System.Collections.Generic;
using Rii.Game.Visual;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>
    /// Полотно інтерфейсу з масштабом від макета 1280×720 і власною системою подій миші.
    /// Малюється камерою, тому потрапляє на знімки з тестів.
    /// </summary>
    public sealed class UiCanvas : MonoBehaviour
    {
        private readonly List<RaycastResult> _hits = new List<RaycastResult>();

        private EventSystem _events;
        private InputActionAsset _actions;

        public void Init(Camera camera)
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 5f;
            canvas.sortingOrder = SortingOrders.Interface;
            // Без цього темні кольори округлюються в лінійному просторі й помітно відходять від макета.
            canvas.vertexColorAlwaysGammaSpace = true;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(HudLayout.ReferenceWidth, HudLayout.ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            gameObject.AddComponent<GraphicRaycaster>();
            CreateEventSystem();
        }

        /// <summary>Чи лежить під точкою екрана панель або кнопка, яка перехоплює кліки.</summary>
        public bool IsCovered(Vector2 screenPoint)
        {
            _hits.Clear();
            _events.RaycastAll(new PointerEventData(_events) { position = screenPoint }, _hits);
            return _hits.Count > 0;
        }

        private void CreateEventSystem()
        {
            // Лише миша: без дій «підтвердити» й «навігація» Пробіл і Enter не натискають кнопок.
            _actions = ScriptableObject.CreateInstance<InputActionAsset>();
            var map = _actions.AddActionMap("UI");
            var point = map.AddAction("Point", InputActionType.PassThrough, "<Pointer>/position");
            var click = map.AddAction("Click", InputActionType.PassThrough, "<Pointer>/press");

            // Об'єкт неактивний, доки модуль не отримає дії, інакше він візьме стандартні.
            var go = new GameObject("EventSystem");
            go.SetActive(false);
            go.transform.SetParent(transform.parent, false);
            _events = go.AddComponent<EventSystem>();
            var module = go.AddComponent<InputSystemUIInputModule>();
            module.actionsAsset = _actions;
            module.point = InputActionReference.Create(point);
            module.leftClick = InputActionReference.Create(click);
            go.SetActive(true);
        }

        private void OnDestroy()
        {
            if (_actions != null)
                Destroy(_actions);
        }
    }
}
