using System;
using Rii.Grid;
using UnityEngine;

namespace Rii.Navigation
{
    /// <summary>
    /// Теплокарта Рою (GDD: «Навігатор»): скільки шкоди вороги зазнали на кожній клітинці.
    /// Шкода поточної хвилі впливає на маршрути лише після її кінця, тож прогноз,
    /// який бачить гравець, під час атаки не змінюється.
    /// </summary>
    public sealed class DangerMap
    {
        public const float MaxDanger = 100f;

        private readonly GridMap _grid;
        private readonly float[,] _remembered;
        private readonly float[,] _thisWave;
        private float _worst;

        public DangerMap(GridMap grid)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _remembered = new float[grid.Width, grid.Height];
            _thisWave = new float[grid.Width, grid.Height];
        }

        /// <summary>Запам'ятовує шкоду, якої ворог зазнав на клітинці.</summary>
        public void Record(Vector2Int cell, float damage)
        {
            EnsureInside(cell);
            if (float.IsNaN(damage) || damage < 0f)
                throw new ArgumentOutOfRangeException(nameof(damage), damage, "Шкода не може бути від'ємною");

            _thisWave[cell.x, cell.y] += damage;
        }

        /// <summary>
        /// Хвиля закінчилася: її шкода додається до спогадів, а все разом ділиться навпіл.
        /// Тому кожна наступна хвиля важить удвічі більше за попередню.
        /// </summary>
        public void EndWave()
        {
            _worst = 0f;
            for (var x = 0; x < _grid.Width; x++)
            {
                for (var y = 0; y < _grid.Height; y++)
                {
                    _remembered[x, y] = (_remembered[x, y] + _thisWave[x, y]) * 0.5f;
                    _thisWave[x, y] = 0f;
                    _worst = Math.Max(_worst, _remembered[x, y]);
                }
            }
        }

        /// <summary>Небезпека клітинки від 0 до 100; у найгіршої клітинки поля завжди 100.</summary>
        public float DangerAt(Vector2Int cell)
        {
            EnsureInside(cell);
            return _worst > 0f ? MaxDanger * _remembered[cell.x, cell.y] / _worst : 0f;
        }

        /// <summary>cost(c) = 10 + α × danger(c).</summary>
        /// <param name="caution">Коефіцієнт α: 0 — ворог не зважає на небезпеку.</param>
        public float StepCost(Vector2Int cell, float caution) =>
            Pathfinder.BaseStepCost + caution * DangerAt(cell);

        private void EnsureInside(Vector2Int cell)
        {
            if (!_grid.IsInside(cell))
                throw new ArgumentOutOfRangeException(nameof(cell), $"Клітинка {cell} поза полем.");
        }
    }
}
