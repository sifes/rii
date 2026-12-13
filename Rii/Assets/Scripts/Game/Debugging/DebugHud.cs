using Rii.Economy;
using UnityEngine;

namespace Rii.Game.Debugging
{
    /// <summary>
    /// Налагоджувальна панель прототипу: золото й кнопка «+500 золота».
    /// Справжній HUD з'явиться на етапі 2 за макетом.
    /// </summary>
    public sealed class DebugHud : MonoBehaviour
    {
        private const int CheatGold = 500;

        private Wallet _wallet;
        private GUIStyle _label;
        private GUIStyle _button;

        public void Init(Wallet wallet)
        {
            _wallet = wallet;
        }

        private void OnGUI()
        {
            if (_wallet == null)
                return;

            _label ??= new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
            _button ??= new GUIStyle(GUI.skin.button) { fontSize = 16 };

            GUILayout.BeginArea(new Rect(12, 8, 400, 40));
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Золото: {_wallet.Gold}", _label, GUILayout.Width(170));
            if (GUILayout.Button($"+{CheatGold} золота", _button, GUILayout.Width(160), GUILayout.Height(30)))
                _wallet.Add(CheatGold);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }
    }
}
