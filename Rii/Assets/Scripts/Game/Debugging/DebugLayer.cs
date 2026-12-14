using Rii.Game.UI;
using Rii.Game.Visual;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Debugging
{
    /// <summary>
    /// Шар F3: теплокарта Рою на полі й журнал Директора. Показує, що Рій знає і як вирішує,
    /// працює і на паузі, і в зібраній грі. Правил не змінює і кліків не перехоплює.
    /// </summary>
    public sealed class DebugLayer : MonoBehaviour
    {
        private GameSession _session;

        public HeatView Heat { get; private set; }
        public JournalPanel Journal { get; private set; }
        public bool IsVisible { get; private set; }

        public void Init(GameSession session, UiTheme theme, ShapeFactory shapes)
        {
            _session = session;
            Journal = session.Hud.Journal;

            var heat = new GameObject("Heat");
            heat.transform.SetParent(transform, false);
            Heat = heat.AddComponent<HeatView>();
            Heat.Init(session.Grid, session.Navigator.Danger, shapes, theme.Regular);

            // Небезпека змінюється лише з кінцем хвилі, і прогноз маршруту перераховується тоді ж.
            _session.RouteChanged += Heat.Refresh;
            SetVisible(false);
        }

        public void SetVisible(bool isVisible)
        {
            IsVisible = isVisible;
            Heat.SetVisible(isVisible);
            Journal.gameObject.SetActive(isVisible);
        }

        private void OnDestroy()
        {
            if (_session != null)
                _session.RouteChanged -= Heat.Refresh;
        }

        private void Update()
        {
            if (_session != null && Keyboard.current is { } keyboard && keyboard.f3Key.wasPressedThisFrame)
                SetVisible(!IsVisible);
        }
    }
}
