using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class GoldPickup : MonoBehaviour
{
    [SerializeField] private int value = 1;
    [SerializeField] private float magnetRadius = 1.5f;
    [SerializeField] private float flySpeed = 8f;
    [SerializeField] private float scatterRadius = 0.6f;
    [SerializeField] private float scatterTime = 0.3f;
    [SerializeField] private float bounceHeight = 0.3f;
    [SerializeField] private Vector2 playerOffset = new(0f, 0.4f);

    [Header("Animation")]
    [SerializeField] private Sprite[] spinFrames;
    [SerializeField] private Sprite[] collectFrames;
    [SerializeField] private float frameTime = 0.08f;
    [SerializeField] private int collectSortingOrder = 200;

    private SpriteRenderer spriteRenderer;
    private Transform player;
    private Health playerHealth;
    private Vector3 dropPosition;
    private Vector3 landPosition;
    private int spinStart;
    private float age;
    private bool attracted;
    private bool collected;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        player = playerObject.transform;
        playerHealth = playerObject.GetComponent<Health>();
        dropPosition = transform.position;
        landPosition = dropPosition + (Vector3)(Random.insideUnitCircle * scatterRadius);
        spinStart = Random.Range(0, spinFrames.Length);
    }

    public void Attract()
    {
        attracted = true;
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (collected)
        {
            PlayCollect();
            return;
        }

        if (spinFrames.Length > 0)
            spriteRenderer.sprite = spinFrames[((int)(age / frameTime) + spinStart) % spinFrames.Length];

        if (age < scatterTime)
        {
            float t = age / scatterTime;
            transform.position = Vector3.Lerp(dropPosition, landPosition, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * bounceHeight);
            return;
        }

        if (playerHealth.IsDead)
            return;

        Vector3 target = player.position + (Vector3)playerOffset;
        if (!attracted && Vector2.Distance(transform.position, target) > magnetRadius)
            return;

        attracted = true;
        transform.position = Vector3.MoveTowards(transform.position, target, flySpeed * Time.deltaTime);
        if (Vector2.Distance(transform.position, target) > 0.05f)
            return;

        Wallet.AddRunGold(value);
        collected = true;
        age = 0f;
        spriteRenderer.sortingOrder = collectSortingOrder;
    }

    private void PlayCollect()
    {
        transform.position = player.position + (Vector3)playerOffset;
        int frame = (int)(age / frameTime);
        if (frame >= collectFrames.Length)
        {
            Destroy(gameObject);
            return;
        }

        spriteRenderer.sprite = collectFrames[frame];
    }
}
