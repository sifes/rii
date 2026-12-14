using System;
using System.Collections.Generic;
using Rii.Game.Config;
using Rii.Game.Grid;
using Rii.Game.Towers;
using Rii.Session;
using Rii.Waves;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Input
{
    /// <summary>
    /// Миша й гарячі клавіші рівня (GDD: «Керування»): 1–4 вибирають вежу, ЛКМ ставить,
    /// ЛКМ на вежу відкриває її панель,
    /// U покращує, S продає, ПКМ знімає вибір, Пробіл починає хвилю раніше, F вмикає ×2, Esc діє за <see cref="EscapeRule"/>.
    /// На паузі й після кінця рівня працює лише Esc.
    /// Клік по інтерфейсу до поля не доходить: під ним CellHighlighter не дає клітинки.
    /// </summary>
    // Після CellHighlighter, щоб клік діяв на клітинку під курсором у цьому ж кадрі.
    [DefaultExecutionOrder(100)]
    public sealed class LevelInput : MonoBehaviour
    {
        private static readonly Key[] TowerKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

        private IReadOnlyList<TowerConfig> _shop;
        private TowerBuilder _builder;
        private TowerInspector _inspector;
        private CellHighlighter _highlighter;
        private WaveCycle _waves;
        private GameSpeed _speed;
        private Action _onEscape;

        /// <param name="shop">Вежі в порядку клавіш 1–4.</param>
        public void Init(IReadOnlyList<TowerConfig> shop, TowerBuilder builder, TowerInspector inspector, CellHighlighter highlighter,
            WaveCycle waves, GameSpeed speed, Action onEscape)
        {
            _shop = shop;
            _builder = builder;
            _inspector = inspector;
            _highlighter = highlighter;
            _waves = waves;
            _speed = speed;
            _onEscape = onEscape;
        }

        private void Update()
        {
            if (_shop == null)
                return;

            // Esc, що зняв паузу, не має впустити решту натискань цього ж кадру.
            var isPlaying = !_speed.IsPaused && !_waves.IsFinished;
            if (Keyboard.current is { } escape && escape.escapeKey.wasPressedThisFrame)
                _onEscape();
            if (!isPlaying || _speed.IsPaused)
                return;

            if (Keyboard.current is { } keyboard)
                ReadKeyboard(keyboard);
            if (Mouse.current is { } mouse)
                ReadMouse(mouse);
        }

        private void ReadKeyboard(Keyboard keyboard)
        {
            for (var i = 0; i < TowerKeys.Length && i < _shop.Count; i++)
            {
                if (keyboard[TowerKeys[i]].wasPressedThisFrame)
                    _builder.Select(_shop[i]);
            }

            if (keyboard.spaceKey.wasPressedThisFrame)
                _waves.StartWaveNow();
            if (keyboard.fKey.wasPressedThisFrame)
                _speed.ToggleFast();
            if (keyboard.uKey.wasPressedThisFrame)
                _inspector.TryUpgrade();
            if (keyboard.sKey.wasPressedThisFrame)
                _inspector.TrySell();
        }

        private void ReadMouse(Mouse mouse)
        {
            if (mouse.rightButton.wasPressedThisFrame)
            {
                _builder.Deselect();
                _inspector.Close();
            }
            else if (mouse.leftButton.wasPressedThisFrame && _highlighter.HoveredCell is { } cell)
            {
                if (_inspector.Inspect(cell))
                    return;
                _inspector.Close();
                _builder.TryPlace(cell);
            }
        }
    }
}
