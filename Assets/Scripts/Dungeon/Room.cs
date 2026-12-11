using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Room : MonoBehaviour
{
    [Header("Doors")]
    [SerializeField] private RoomDoor north;
    [SerializeField] private RoomDoor east;
    [SerializeField] private RoomDoor south;
    [SerializeField] private RoomDoor west;

    [Header("Spawning")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private Transform[] chestPoints;
    [SerializeField] private bool isStartRoom;

    private readonly List<Health> enemies = new();
    private DungeonManager manager;

    public bool IsCleared { get; private set; }
    public bool EncounterStarted { get; private set; }
    public Vector3 Center => transform.position;

    public void Setup(DungeonManager owner, bool hasNorth, bool hasEast, bool hasSouth, bool hasWest)
    {
        manager = owner;
        north.SetConnected(hasNorth);
        east.SetConnected(hasEast);
        south.SetConnected(hasSouth);
        west.SetConnected(hasWest);
        IsCleared = isStartRoom;
    }

    public void PlaceChest(Chest prefab)
    {
        if (chestPoints == null || chestPoints.Length == 0)
            return;

        Transform point = chestPoints[Random.Range(0, chestPoints.Length)];
        Instantiate(prefab, point.position, Quaternion.identity, transform);
    }

    public void StartEncounter(List<GameObject> enemyPrefabs)
    {
        EncounterStarted = true;

        List<Transform> points = new(spawnPoints);
        Shuffle(points);
        for (int i = 0; i < enemyPrefabs.Count; i++)
        {
            Vector3 position = points[i % points.Count].position;
            if (i >= points.Count)
                position += (Vector3)Random.insideUnitCircle;

            GameObject enemy = Instantiate(enemyPrefabs[i], position, Quaternion.identity, transform);
            Health health = enemy.GetComponent<Health>();
            manager.ScaleEnemy(health);
            enemies.Add(health);
        }

        SetDoorsLocked(true);
    }

    private void Update()
    {
        if (!EncounterStarted || IsCleared)
            return;

        int alive = enemies.Count;
        enemies.RemoveAll(e => e == null || e.IsDead);
        manager.EnemiesDefeated += alive - enemies.Count;
        if (enemies.Count > 0)
            return;

        IsCleared = true;
        SetDoorsLocked(false);
        foreach (Pickup pickup in GetComponentsInChildren<Pickup>())
            pickup.Attract();
        manager.OnRoomCleared(this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            manager.OnPlayerEnteredRoom(this);
    }

    private void SetDoorsLocked(bool locked)
    {
        north.SetLocked(locked);
        east.SetLocked(locked);
        south.SetLocked(locked);
        west.SetLocked(locked);
    }

    private static void Shuffle(List<Transform> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
