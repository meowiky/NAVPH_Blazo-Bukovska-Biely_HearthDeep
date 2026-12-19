using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class DungeonManager : MonoBehaviour
{
    private const float ExitSpacing = 3.5f;

    [SerializeField] private DungeonConfig config;

#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset returnScene;
#endif
    [SerializeField, HideInInspector] private string returnSceneName;

    [Header("Village upgrades")]
    [SerializeField] private TownHallData townHall;
    [SerializeField] private ShieldmasterData shieldmaster;

    [Header("Run end")]
    [SerializeField] private DifficultyData difficulty;
    [SerializeField] private float deathDelay = 2f;
    [SerializeField] private RunSummaryWindow runSummary;
    [SerializeField] private WinScreen winScreen;

    [Header("Events")]
    [SerializeField] private UnityEvent<int> onFloorStarted;
    [SerializeField] private UnityEvent onRunEnded;

    private Transform floorRoot;
    private Transform player;
    private Health playerHealth;
    private int unclearedCount;

    public static DungeonManager Instance { get; private set; }
    public int CurrentFloor { get; private set; }
    public int EnemiesDefeated { get; set; }
    public float HealthMultiplier => config.GetHealthMultiplier(CurrentFloor) * difficulty.GetHealthMultiplier(GameSettings.Difficulty);
    public float DamageMultiplier => config.GetDamageMultiplier(CurrentFloor) * difficulty.GetDamageMultiplier(GameSettings.Difficulty);
    public float GoldMultiplier => config.GetGoldMultiplier(CurrentFloor) * difficulty.GetGoldMultiplier(GameSettings.Difficulty);

    public void ScaleEnemy(Health enemy)
    {
        enemy.SetMaxHealth(Mathf.RoundToInt(enemy.MaxHealth * HealthMultiplier));
        enemy.DamageMultiplier = DamageMultiplier;
    }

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
        Elixirs.StartRun();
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
        EndRun(RunOutcome.ReturnedSafely, Wallet.RunGold, 0);
    }

    // final boss died, freeze game and show the win screen
    public void WinRun()
    {
        Time.timeScale = 0f;
        winScreen.Show();
    }

    // finish run after victory screen
    public void ShowVictorySummary()
    {
        EndRun(RunOutcome.Victory, Wallet.RunGold, 0);
    }

    private void OnPlayerDied()
    {
        int collected = Wallet.RunGold;
        int lost = Wallet.LoseRunGold(difficulty.GetGoldLostOnDeath(GameSettings.Difficulty));
        Elixirs.LoseCarried();
        StartCoroutine(EndRunAfterDeath(collected, lost));
    }

    private IEnumerator EndRunAfterDeath(int collected, int lost)
    {
        yield return new WaitForSeconds(deathDelay);
        EndRun(RunOutcome.Died, collected, lost);
    }

    private void EndRun(RunOutcome outcome, int collected, int lost)
    {
        int banked = Wallet.RunGold;
        Wallet.BankRunGold();
        Elixirs.BankCarried();
        onRunEnded.Invoke();

        // freezing the dungeon becasuse enemies were running around
        Time.timeScale = 0f;
        runSummary.Show(outcome, CurrentFloor, EnemiesDefeated, collected, lost, banked, Wallet.Gold);
    }

    public void LoadReturnScene()
    {
        // stays frozen, needs to unfreze
        Time.timeScale = 1f;
        SceneManager.LoadScene(returnSceneName);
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
        List<Room> chestRooms = new();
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
            else
                chestRooms.Add(room);
        }

        PlaceChests(chestRooms);

        onFloorStarted.Invoke(floor);
    }

    private void PlaceChests(List<Room> rooms)
    {
        if (config.ChestPrefab == null)
            return;

        int count = Mathf.Min(config.GetChestCount(), rooms.Count);
        for (int i = 0; i < count; i++)
        {
            int pick = Random.Range(i, rooms.Count);
            (rooms[i], rooms[pick]) = (rooms[pick], rooms[i]);
            rooms[i].PlaceChest(config.ChestPrefab);
        }
    }

    private void SpawnExits(Room room)
    {
        // exits spawn in the center of room, side by side when both are there
        bool hasDown = CurrentFloor < config.LastFloor;
        float offset = hasDown ? ExitSpacing : 0f;
        Instantiate(config.ExitUpPrefab, room.Center + Vector3.left * offset, Quaternion.identity, room.transform);

        if (hasDown)
            Instantiate(config.StairsDownPrefab, room.Center + Vector3.right * offset, Quaternion.identity, room.transform);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        returnSceneName = returnScene != null ? returnScene.name : "";
    }
#endif
}
