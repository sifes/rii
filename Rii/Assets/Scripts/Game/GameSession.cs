using Rii.Game.Config;
using UnityEngine;

namespace Rii.Game
{
    /// <summary>
    /// Корінь композиції сцени: створює логіку рівня й під'єднує до неї подання.
    /// Перезавантаження домену при вході в Play mode вимкнено, тому стан гри живе
    /// лише в екземплярах, а не в статичних полях.
    /// </summary>
    public sealed class GameSession : MonoBehaviour
    {
        [SerializeField] private LevelConfig level;

        public LevelConfig Level => level;

        private void Awake()
        {
            if (level == null)
            {
                Debug.LogError("GameSession: не задано LevelConfig. Зберіть сцену через меню Rii → Зібрати сцену прототипу.", this);
                enabled = false;
            }
        }
    }
}
