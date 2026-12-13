using System.Collections.Generic;
using Rii.Game.Config;
using Rii.Game.Grid;
using Rii.Game.Towers;
using Rii.Waves;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Input
{
    /// <summary>
    /// Миша й гарячі клавіші рівня (GDD: «Керування»): 1–4 вибирають вежу, ЛКМ ставить,
    /// ПКМ знімає вибір, Пробіл починає хвилю раніше.
    /// </summary>
    // Після CellHighlighter, щоб клік діяв на клітинку під курсором у цьому ж кадрі.
    [DefaultExecutionOrder(100)]
    public sealed class LevelInput : MonoBehaviour
    {
        private static readonly Key[] TowerKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

        private IReadOnlyList<TowerConfig> _shop;
        private TowerBuilder _builder;
        private CellHighlighter _highlighter;
        private WaveCycle _waves;

        /// <param name="shop">Вежі в порядку клавіш 1–4.</param>
        public void Init(IReadOnlyList<TowerConfig> shop, TowerBuilder builder, CellHighlighter highlighter, WaveCycle waves)
        {
            _shop = shop;
            _builder = builder;
            _highlighter = highlighter;
            _waves = waves;
        }

        private void Update()
        {
            if (_shop == null)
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
        }

        private void ReadMouse(Mouse mouse)
        {
            if (mouse.rightButton.wasPressedThisFrame)
                _builder.Deselect();
            else if (mouse.leftButton.wasPressedThisFrame && _highlighter.HoveredCell is { } cell)
                _builder.TryPlace(cell);
        }
    }
}
