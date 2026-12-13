#if UNITY_EDITOR
using System.Collections.Generic;
using Rii.Economy;
using Rii.Game.Enemies;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Rii.Game.Debugging
{
    /// <summary>
    /// Клавіші для перевірки рівня в редакторі: G дає золото, K знищує всіх на полі.
    /// У зібрану гру не потрапляє.
    /// </summary>
    public sealed class DebugKeys : MonoBehaviour
    {
        private const int Gold = 500;
        private const float LethalDamage = 1e6f;

        private Wallet _wallet;
        private EnemyRegistry _enemies;

        public void Init(Wallet wallet, EnemyRegistry enemies)
        {
            _wallet = wallet;
            _enemies = enemies;
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (_wallet == null || keyboard == null)
                return;

            if (keyboard.gKey.wasPressedThisFrame)
                _wallet.Add(Gold);
            if (keyboard.kKey.wasPressedThisFrame)
            {
                // Вбитий ворог одразу зникає з реєстру, тому йдемо по копії.
                foreach (var enemy in new List<Enemy>(_enemies.Alive))
                    enemy.TakeDamage(LethalDamage, TowerKind.Laser);
            }
        }
    }
}
#endif
