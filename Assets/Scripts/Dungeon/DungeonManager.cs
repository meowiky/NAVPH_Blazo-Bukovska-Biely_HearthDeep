using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class DungeonManager : MonoBehaviour
{
    [SerializeField] private DungeonConfig config;

#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset returnScene;
#endif
    [SerializeField, HideInInspector] private string returnSceneName;

    [Header("Village upgrades")]
    [SerializeField] private TownHallData townHall;
    [SerializeField] private ShieldmasterData shieldmaster;

    [Header("Death")]
    [SerializeField] private DifficultyData difficulty;
    [SerializeField] private float deathDelay = 2f;

    [Header("Events")]
    [SerializeField] private UnityEvent<int> onFloorStarted;
    [SerializeField] private UnityEvent onRunEnded;

    private Transform floorRoot;
    private Transform player;
    private Health playerHealth;
    private int unclearedCount;

    public static DungeonManager Instance { get; private set; }
    public int CurrentFloor { get; private set; }
    public float GoldMultiplier => config.GetGoldMultiplier(CurrentFloor);

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<Health>();
        playerHealth.Died += OnPlayerDied;
        Wallet.StartRun();
        ApplyVillageUpgrades();
        BuildFloor(1);
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.Died -= OnPlayerDied;
    }

    private void ApplyVillageUpgrades()
    {
        player.GetComponent<MeleeAttack>().Tier = VillageProgress.GetTier(BuildingType.Blacksmith);

        Health health = player.GetComponent<Health>();
        health.SetMaxHealth(townHall.GetMaxHealth(VillageProgress.GetTier(BuildingType.TownHall)));
        health.SetDamageReduction(shieldmaster.GetDamageReduction(VillageProgress.GetTier(BuildingType.Shieldmaster)));
    }

    public void GoDown()
    {
        BuildFloor(CurrentFloor + 1);
    }

    public void ReturnToVillage()
    {
        Wallet.BankRunGold();
        onRunEnded.Invoke();
        SceneManager.LoadScene(returnSceneName);
    }

    private void OnPlayerDied()
    {
        Wallet.LoseRunGold(difficulty.GetGoldLostOnDeath(GameSettings.Difficulty));
        StartCoroutine(ReturnAfterDeath());
    }

    private IEnumerator ReturnAfterDeath()
    {
        yield return new WaitForSeconds(deathDelay);
        ReturnToVillage();
    }

    public void OnPlayerEnteredRoom(Room room)
    {
        if (room.IsCleared || room.EncounterStarted)
            return;
        GameObject boss = unclearedCount == 1 ? config.GetBoss(CurrentFloor) : null;
        room.StartEncounter(boss != null ? new List<GameObject> { boss } : config.PickEnemies(CurrentFloor));
    }

    public void OnRoomCleared(Room room)
    {
        unclearedCount--;
        if (unclearedCount == 0)
            SpawnExits(room);
    }

    private void BuildFloor(int floor)
    {
        CurrentFloor = floor;

        if (floorRoot != null)
            Destroy(floorRoot.gameObject);
        floorRoot = new GameObject($"Floor {floor}").transform;
        floorRoot.SetParent(transform, false);

        HashSet<Vector2Int> cells = DungeonGenerator.Generate(config.GetRoomCount(floor));
        unclearedCount = cells.Count - 1;
        foreach (Vector2Int cell in cells)
        {
            bool isStart = cell == Vector2Int.zero;
            Room prefab = isStart ? config.StartRoomPrefab : config.GetRandomBasicRoom();
            Vector3 position = new(cell.x * config.RoomSize.x, cell.y * config.RoomSize.y, 0f);

            Room room = Instantiate(prefab, position, Quaternion.identity, floorRoot);
            room.Setup(this,
                cells.Contains(cell + Vector2Int.up),
                cells.Contains(cell + Vector2Int.right),
                cells.Contains(cell + Vector2Int.down),
                cells.Contains(cell + Vector2Int.left));

            if (isStart)
                player.position = room.Center;
        }

        onFloorStarted.Invoke(floor);
    }

    private void SpawnExits(Room room)
    {
        // exits spawn in the center of room
        Instantiate(config.ExitUpPrefab, room.Center + Vector3.left * 1.5f, Quaternion.identity, room.transform);

        if (CurrentFloor < config.LastFloor)
            Instantiate(config.StairsDownPrefab, room.Center + Vector3.right * 1.5f, Quaternion.identity, room.transform);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        returnSceneName = returnScene != null ? returnScene.name : "";
    }
#endif
}
