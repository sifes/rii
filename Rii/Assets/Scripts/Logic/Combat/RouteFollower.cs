using System;
using System.Collections.Generic;
using Rii.Grid;
using UnityEngine;

namespace Rii.Combat
{
    /// <summary>
    /// Рух уздовж маршруту з клітинок. Рух задається відстанню, а не часом,
    /// тож сповільнення просто зменшує пройдену відстань.
    /// </summary>
    public sealed class RouteFollower
    {
        private readonly List<Vector2Int> _path = new List<Vector2Int>();
        private int _index;

        // Частка шляху від поточної клітинки до наступної, від 0 до 1.
        private float _progress;

        public RouteFollower(IReadOnlyList<Vector2Int> path)
        {
            if (path == null)
                throw new ArgumentNullException(nameof(path));
            if (path.Count == 0)
                throw new ArgumentException("Маршрут порожній", nameof(path));

            _path.AddRange(path);
        }

        /// <summary>Остання досягнута клітинка.</summary>
        public Vector2Int CurrentCell => _path[_index];

        /// <summary>Клітинка, куди йдемо зараз; у кінці маршруту — остання клітинка.</summary>
        public Vector2Int NextCell => ReachedEnd ? CurrentCell : _path[_index + 1];

        public bool ReachedEnd => _index == _path.Count - 1;

        public Vector2 Position =>
            Vector2.Lerp(CellMath.CellCenter(CurrentCell), CellMath.CellCenter(NextCell), _progress);

        /// <summary>Скільки клітинок лишилося до кінця маршруту.</summary>
        public float RemainingPathLength => _path.Count - 1 - _index - _progress;

        public void Advance(float distanceCells)
        {
            if (float.IsNaN(distanceCells) || distanceCells < 0f)
                throw new ArgumentOutOfRangeException(nameof(distanceCells), distanceCells, "Відстань не може бути від'ємною");
            if (ReachedEnd)
                return;

            _progress += distanceCells;
            while (_progress >= 1f && !ReachedEnd)
            {
                _progress -= 1f;
                _index++;
            }

            if (ReachedEnd)
                _progress = 0f;
        }

        /// <summary>
        /// Змінює маршрут без стрибка: спершу дійти до <see cref="NextCell"/>, далі новим шляхом.
        /// </summary>
        /// <param name="pathFromNextCell">Шлях, що починається з <see cref="NextCell"/>.</param>
        public void Reroute(IReadOnlyList<Vector2Int> pathFromNextCell)
        {
            if (pathFromNextCell == null)
                throw new ArgumentNullException(nameof(pathFromNextCell));
            if (pathFromNextCell.Count == 0 || pathFromNextCell[0] != NextCell)
                throw new ArgumentException($"Новий шлях має починатися з клітинки {NextCell}", nameof(pathFromNextCell));
            if (ReachedEnd)
                return;

            var current = CurrentCell;
            _path.Clear();
            _path.Add(current);
            _path.AddRange(pathFromNextCell);
            _index = 0;
        }
    }
}
