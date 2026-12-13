using System;
using System.Collections.Generic;
using System.Linq;
using Rii.Economy;
using Rii.Game.Config;
using Rii.Game.Towers;
using Rii.Waves;
using UnityEngine;

namespace Rii.Game.Debugging
{
    /// <summary>
    /// Налагоджувальна панель прототипу: золото, життя, хвиля, таймер і кінець рівня.
    /// Справжній HUD з'явиться на етапі 2 за макетом.
    /// </summary>
    public sealed class DebugHud : MonoBehaviour
    {
        private const int CheatGold = 500;

        // Панель розрахована на 1280×720 і масштабується разом із вікном,
        // щоб кнопки завжди лишалися над полем і не закривали клітинок.
        private const float DesignWidth = 1280f;
        private const float DesignHeight = 720f;

        private Wallet _wallet;
        private CoreLives _lives;
        private WaveCycle _waves;
        private TowerBuilder _builder;
        private string _shopText;
        private Action _restart;
        private GUIStyle _label;
        private GUIStyle _button;
        private GUIStyle _title;

        public void Init(Wallet wallet, CoreLives lives, WaveCycle waves, TowerBuilder builder,
            IReadOnlyList<TowerConfig> shop, Action restart)
        {
            _wallet = wallet;
            _lives = lives;
            _waves = waves;
            _builder = builder;
            _shopText = string.Join("   ", shop.Select((tower, i) => $"{i + 1} — {tower.DisplayName} ({tower.Cost})"));
            _restart = restart;
        }

        private void OnGUI()
        {
            if (_waves == null)
                return;

            _label ??= new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
            _button ??= new GUIStyle(GUI.skin.button) { fontSize = 16 };
            _title ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 40,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
            };

            var scale = Mathf.Min(Screen.width / DesignWidth, Screen.height / DesignHeight);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            DrawStatus();
            DrawSelection();
            if (_waves.IsFinished)
                DrawResult(Screen.width / scale, Screen.height / scale);
        }

        private void DrawStatus()
        {
            GUILayout.BeginArea(new Rect(12, 8, DesignWidth - 24, 40));
            GUILayout.BeginHorizontal();
            GUILayout.Label($"Золото: {_wallet.Gold}", _label, GUILayout.Width(150));
            GUILayout.Label($"Життя: {_lives.Current}/{_lives.Max}", _label, GUILayout.Width(150));
            GUILayout.Label($"Хвиля: {_waves.Wave} / {_waves.TotalWaves}", _label, GUILayout.Width(160));
            GUILayout.Label(PhaseText(), _label, GUILayout.Width(210));

            if (_waves.Phase == WavePhase.Build &&
                GUILayout.Button("Почати хвилю (Пробіл)", _button, GUILayout.Width(210), GUILayout.Height(30)))
                _waves.StartWaveNow();

            GUILayout.FlexibleSpace();
            if (GUILayout.Button($"+{CheatGold} золота", _button, GUILayout.Width(140), GUILayout.Height(30)))
                _wallet.Add(CheatGold);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawSelection()
        {
            var selected = _builder.Selected != null ? _builder.Selected.DisplayName : "нічого";
            GUI.Label(new Rect(12f, 46f, DesignWidth - 24f, 30f), $"Вибрано: {selected}      {_shopText}      ПКМ — скасувати", _label);
        }

        private void DrawResult(float width, float height)
        {
            var panel = new Rect((width - 360f) * 0.5f, (height - 170f) * 0.5f, 360f, 170f);
            GUI.Box(panel, GUIContent.none);
            GUI.Label(new Rect(panel.x, panel.y + 20f, panel.width, 60f), PhaseText(), _title);
            if (GUI.Button(new Rect(panel.x + 100f, panel.y + 105f, 160f, 40f), "Ще раз", _button))
                _restart();
        }

        private string PhaseText()
        {
            switch (_waves.Phase)
            {
                case WavePhase.Build: return $"Будівництво: {Mathf.CeilToInt(_waves.BuildTimeLeft)} с";
                case WavePhase.Attack: return "Атака";
                case WavePhase.Victory: return "Перемога";
                default: return "Поразка";
            }
        }
    }
}
