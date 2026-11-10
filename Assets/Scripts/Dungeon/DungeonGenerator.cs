using System.Collections.Generic;
using UnityEngine;

// here we decide where rooms get spawned and where
public static class DungeonGenerator
{
    private static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    public static HashSet<Vector2Int> Generate(int roomCount)
    {
        HashSet<Vector2Int> cells = new() { Vector2Int.zero };
        List<Vector2Int> cellList = new() { Vector2Int.zero };

        while (cells.Count < roomCount)
        {
            Vector2Int from = cellList[Random.Range(0, cellList.Count)];
            Vector2Int next = from + Directions[Random.Range(0, Directions.Length)];

            // we only add a new block if it will be connected only to that one so we dont spawn blobs but it branches out
            if (cells.Contains(next) || CountNeighbours(cells, next) > 1)
                continue;

            cells.Add(next);
            cellList.Add(next);
        }
        return cells;
    }

    private static int CountNeighbours(HashSet<Vector2Int> cells, Vector2Int cell)
    {
        int count = 0;
        foreach (Vector2Int direction in Directions)
        {
            if (cells.Contains(cell + direction))
                count++;
        }
        return count;
    }
}
