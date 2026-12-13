using System;
using Rii.Economy;
using UnityEngine;

namespace Rii.Game.Debugging
{
    /// <summary>
    /// Налагоджувальна панель прототипу: золото, життя Ядра, кнопки «+500 золота»
    /// і «Тестовий Біт». Справжній HUD з'явиться на етапі 2 за макетом.
    /// </summary>
    public sealed class DebugHud : MonoBehaviour
    {
        private const int CheatGold = 500;

        private Wallet _wallet;
        private CoreLives _lives;
        private Action _spawnTestEnemy;
        private GUIStyle _label;
        private GUIStyle _button;

        public void Init(Wallet wallet, CoreLives lives, Action spawnTestEnemy)
        {
            _wallet = wallet;
            _lives = lives;
            _spawnTestEnemy = spawnTestEnemy;
        }

        private void OnGUI()
        {
            if (_wallet == null)
                return;

            _label ??= new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
            _button ??= new GUIStyle(GUI.skin.button) { fontSize = 16 };

            GUILayout.BeginArea(new Rect(12, 8, 640, 40));
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Золото: {_wallet.Gold}", _label, GUILayout.Width(150));
            GUILayout.Label($"Життя: {_lives.Current}/{_lives.Max}", _label, GUILayout.Width(150));
            if (GUILayout.Button($"+{CheatGold} золота", _button, GUILayout.Width(140), GUILayout.Height(30)))
                _wallet.Add(CheatGold);
            if (GUILayout.Button("Тестовий Біт", _button, GUILayout.Width(140), GUILayout.Height(30)))
                _spawnTestEnemy();
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }
    }
}
