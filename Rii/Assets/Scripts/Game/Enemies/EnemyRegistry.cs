using System.Collections.Generic;
using Rii.Navigation;
using UnityEngine;

namespace Rii.Game.Enemies
{
    /// <summary>Живі вороги на полі та клітинки, які вони займають.</summary>
    public sealed class EnemyRegistry
    {
        private readonly List<Enemy> _alive = new List<Enemy>();
        private readonly HashSet<Vector2Int> _cells = new HashSet<Vector2Int>();

        public IReadOnlyList<Enemy> Alive => _alive;

        public void Add(Enemy enemy) => _alive.Add(enemy);

        public void Remove(Enemy enemy) => _alive.Remove(enemy);

        /// <summary>
        /// Поточна й наступна клітинка кожного ворога. Набір спільний:
        /// він дійсний до наступного виклику.
        /// </summary>
        public IReadOnlyCollection<Vector2Int> OccupiedCells()
        {
            _cells.Clear();
            foreach (var enemy in _alive)
            {
                _cells.Add(enemy.CurrentCell);
                _cells.Add(enemy.NextCell);
            }
            return _cells;
        }

        /// <summary>Дає кожному ворогу новий шлях до Ядра від клітинки, куди він іде, за його обережністю.</summary>
        public void RerouteAll(Navigator navigator)
        {
            foreach (var enemy in _alive)
            {
                var path = navigator.FindPath(enemy.NextCell, enemy.Config.DangerWeight);
                if (path == null)
                {
                    // PlacementRules такого не допускає, тож це ознака помилки в коді.
                    Debug.LogError($"Ворог на клітинці {enemy.NextCell} втратив шлях до Ядра.", enemy);
                    continue;
                }
                enemy.Reroute(path);
            }
        }
    }
}
