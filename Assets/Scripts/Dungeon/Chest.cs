using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteRenderer), typeof(InteractPrompt))]
public class Chest : MonoBehaviour
{
    [Header("Loot")]
    [SerializeField] private GoldPickup goldPrefab;
    [SerializeField] private int minGold = 15;
    [SerializeField] private int maxGold = 25;
    [SerializeField] private ElixirPickup elixirPrefab;
    [SerializeField, Range(0f, 1f)] private float elixirChance = 0.5f;
    [SerializeField] private Vector2 lootOffset = new(0f, 0.4f);

    [Header("Animation")]
    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] openFrames;
    [SerializeField] private float idleFrameTime = 0.15f;
    [SerializeField] private float openFrameTime = 0.08f;

    private SpriteRenderer spriteRenderer;
    private InteractPrompt prompt;
    private InputAction interactAction;
    private Room room;
    private bool playerInside;
    private bool opened;
    private bool looted;
    private float age;

    private bool CanOpen => !opened && playerInside && (room == null || room.IsCleared);

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        prompt = GetComponent<InteractPrompt>();
        interactAction = InputSystem.actions.FindAction("Player/Interact");
        room = GetComponentInParent<Room>();
    }

    private void Update()
    {
        age += Time.deltaTime;
        prompt.Show(CanOpen);
        if (!opened)
        {
            if (idleFrames.Length > 0)
                spriteRenderer.sprite = idleFrames[(int)(age / idleFrameTime) % idleFrames.Length];

            if (CanOpen && interactAction.WasPressedThisFrame())
            {
                opened = true;
                age = 0f;
            }
            return;
        }

        if (looted)
            return;

        int frame = (int)(age / openFrameTime);
        if (frame < openFrames.Length)
        {
            spriteRenderer.sprite = openFrames[frame];
            return;
        }

        if (openFrames.Length > 0)
            spriteRenderer.sprite = openFrames[^1];

        looted = true;
        SpawnLoot();
    }

    private void SpawnLoot()
    {
        Vector3 position = transform.position + (Vector3)lootOffset;
        float multiplier = DungeonManager.Instance != null ? DungeonManager.Instance.GoldMultiplier : 1f;
        int gold = Mathf.CeilToInt(Random.Range(minGold, maxGold + 1) * multiplier);
        for (int i = 0; i < gold; i++)
            Instantiate(goldPrefab, position, Quaternion.identity, transform.parent).Attract();

        if (elixirPrefab != null && Random.value < elixirChance)
            Instantiate(elixirPrefab, position, Quaternion.identity, transform.parent).Attract();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }
}
