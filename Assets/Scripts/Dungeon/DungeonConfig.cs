using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject prefab;
    public int minFloor = 1;
    public int maxFloor = 99;
    public int weight = 1;
}

[System.Serializable]
public class BossSpawnEntry
{
    public int floor = 5;
    public GameObject prefab;
}

[CreateAssetMenu(menuName = "Hearthdeep/Dungeon Config")]
public class DungeonConfig : ScriptableObject
{
    [Header("Rooms")]
    [SerializeField] private Room startRoomPrefab;
    [SerializeField] private Room[] basicRoomPrefabs;
    [SerializeField] private Vector2 roomSize = new(18f, 12f);

    [Header("Floors")]
    [SerializeField] private int baseRoomCount = 6;
    [SerializeField] private int roomsPerFloor = 1;
    [SerializeField] private int maxRoomCount = 15;
    [SerializeField] private int lastFloor = 5;

    [Header("Enemies")]
    [SerializeField] private List<EnemySpawnEntry> enemies = new();
    [SerializeField] private Vector2Int enemiesPerRoom = new(2, 4);
    [SerializeField] private float extraEnemiesPerFloor = 0.5f;

    [Header("Scaling per floor (0.1 = +10 % each floor)")]
    [SerializeField] private float extraHealthPerFloor = 0.1f;
    [SerializeField] private float extraDamagePerFloor = 0.1f;
    [SerializeField] private float extraGoldPerFloor = 0.25f;

    [Header("Chests")]
    [SerializeField] private Chest chestPrefab;
    [SerializeField] private Vector2Int chestsPerFloor = new(1, 2);

    [Header("Bosses")]
    [SerializeField] private List<BossSpawnEntry> bosses = new();

    [Header("Exits")]
    [SerializeField] private GameObject stairsDownPrefab;
    [SerializeField] private GameObject exitUpPrefab;

    public Room StartRoomPrefab => startRoomPrefab;
    public Vector2 RoomSize => roomSize;
    public int LastFloor => lastFloor;
    public GameObject StairsDownPrefab => stairsDownPrefab;
    public GameObject ExitUpPrefab => exitUpPrefab;
    public Chest ChestPrefab => chestPrefab;

    public int GetRoomCount(int floor) => Mathf.Min(baseRoomCount + (floor - 1) * roomsPerFloor, maxRoomCount);

    public float GetHealthMultiplier(int floor) => 1f + (floor - 1) * extraHealthPerFloor;
    public float GetDamageMultiplier(int floor) => 1f + (floor - 1) * extraDamagePerFloor;
    public float GetGoldMultiplier(int floor) => 1f + (floor - 1) * extraGoldPerFloor;

    public int GetChestCount() => Random.Range(chestsPerFloor.x, chestsPerFloor.y + 1);

    public Room GetRandomBasicRoom() => basicRoomPrefabs[Random.Range(0, basicRoomPrefabs.Length)];

    public GameObject GetBoss(int floor)
    {
        BossSpawnEntry entry = bosses.Find(b => b.floor == floor && b.prefab != null);
        return entry?.prefab;
    }

    public List<GameObject> PickEnemies(int floor)
    {
        List<GameObject> picked = new();
        List<EnemySpawnEntry> pool = enemies.FindAll(e => e.prefab != null && floor >= e.minFloor && floor <= e.maxFloor);
        if (pool.Count == 0)
            return picked;

        int totalWeight = 0;
        foreach (EnemySpawnEntry entry in pool)
            totalWeight += entry.weight;

        int count = Random.Range(enemiesPerRoom.x, enemiesPerRoom.y + 1) + Mathf.FloorToInt((floor - 1) * extraEnemiesPerFloor);
        for (int i = 0; i < count; i++)
        {
            int roll = Random.Range(0, totalWeight);
            foreach (EnemySpawnEntry entry in pool)
            {
                roll -= entry.weight;
                if (roll < 0)
                {
                    picked.Add(entry.prefab);
                    break;
                }
            }
        }
        return picked;
    }
}
