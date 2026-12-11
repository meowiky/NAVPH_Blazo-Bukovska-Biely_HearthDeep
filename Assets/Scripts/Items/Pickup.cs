using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public abstract class Pickup : MonoBehaviour
{
    [SerializeField] private float magnetRadius = 1.5f;
    [SerializeField] private float flySpeed = 8f;
    [SerializeField] private float scatterRadius = 0.6f;
    [SerializeField] private float scatterTime = 0.3f;
    [SerializeField] private float bounceHeight = 0.3f;
    [SerializeField] private Vector2 playerOffset = new(0f, 0.4f);

    private Health playerHealth;
    private Vector3 dropPosition;
    private Vector3 landPosition;
    private bool attracted;
    private bool collected;

    protected SpriteRenderer SpriteRenderer { get; private set; }
    protected Transform Player { get; private set; }
    protected Vector3 PlayerTarget => Player.position + (Vector3)playerOffset;
    protected float Age { get; private set; }

    protected virtual void Awake()
    {
        SpriteRenderer = GetComponent<SpriteRenderer>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        Player = playerObject.transform;
        playerHealth = playerObject.GetComponent<Health>();
        dropPosition = transform.position;
        landPosition = dropPosition + (Vector3)(Random.insideUnitCircle * scatterRadius);
    }

    public void Attract()
    {
        attracted = true;
    }

    private void Update()
    {
        Age += Time.deltaTime;
        if (collected)
        {
            UpdateCollected();
            return;
        }

        UpdateIdle();

        if (Age < scatterTime)
        {
            float t = Age / scatterTime;
            transform.position = Vector3.Lerp(dropPosition, landPosition, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * bounceHeight);
            return;
        }

        if (playerHealth.IsDead)
            return;

        Vector3 target = PlayerTarget;
        if (!attracted && Vector2.Distance(transform.position, target) > magnetRadius)
            return;

        attracted = true;
        transform.position = Vector3.MoveTowards(transform.position, target, flySpeed * Time.deltaTime);
        if (Vector2.Distance(transform.position, target) > 0.05f)
            return;

        collected = true;
        Age = 0f;
        Collect();
    }

    protected virtual void UpdateIdle()
    {
    }

    protected abstract void Collect();

    protected virtual void UpdateCollected()
    {
        Destroy(gameObject);
    }
}
