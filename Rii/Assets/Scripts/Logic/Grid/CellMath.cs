using UnityEngine;

namespace Rii.Grid
{
    /// <summary>
    /// Перехід між світовими координатами й клітинками. Центр клітинки (x, y) лежить у точці (x, y),
    /// а сторона клітинки дорівнює одиниці світу.
    /// </summary>
    public static class CellMath
    {
        public static Vector2 CellCenter(Vector2Int cell) => new Vector2(cell.x, cell.y);

        /// <summary>Клітинка, у яку потрапляє точка. Межа між клітинками належить правій або верхній.</summary>
        public static Vector2Int CellAt(Vector2 position) =>
            new Vector2Int(Mathf.FloorToInt(position.x + 0.5f), Mathf.FloorToInt(position.y + 0.5f));
    }
}
