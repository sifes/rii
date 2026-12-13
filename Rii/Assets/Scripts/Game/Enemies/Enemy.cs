using System;
using System.Collections.Generic;
using Rii.Combat;
using Rii.Game.Config;
using UnityEngine;

namespace Rii.Game.Enemies
{
    /// <summary>Ворог на полі: іде маршрутом і повідомляє, коли дійшов до Ядра.</summary>
    public sealed class Enemy : MonoBehaviour
    {
        private RouteFollower _follower;

        /// <summary>Спрацьовує один раз, коли ворог дійшов до кінця маршруту.</summary>
        public event Action<Enemy> ReachedCore;

        public EnemyConfig Config { get; private set; }
        public Vector2 Position => _follower.Position;
        public Vector2Int CurrentCell => _follower.CurrentCell;
        public Vector2Int NextCell => _follower.NextCell;

        public void Init(EnemyConfig config, IReadOnlyList<Vector2Int> path)
        {
            Config = config;
            _follower = new RouteFollower(path);
            transform.localPosition = _follower.Position;
        }

        /// <param name="pathFromNextCell">Новий шлях, що починається з <see cref="NextCell"/>.</param>
        public void Reroute(IReadOnlyList<Vector2Int> pathFromNextCell) => _follower.Reroute(pathFromNextCell);

        public void Tick(float deltaTime)
        {
            if (_follower.ReachedEnd)
                return;

            _follower.Advance(Config.Speed * deltaTime);
            transform.localPosition = _follower.Position;

            if (_follower.ReachedEnd)
                ReachedCore?.Invoke(this);
        }

        private void Update()
        {
            if (_follower != null)
                Tick(Time.deltaTime);
        }
    }
}
