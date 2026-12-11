using UnityEngine;

public class GoldPickup : Pickup
{
    [SerializeField] private int value = 1;

    [Header("Animation")]
    [SerializeField] private Sprite[] spinFrames;
    [SerializeField] private Sprite[] collectFrames;
    [SerializeField] private float frameTime = 0.08f;
    [SerializeField] private int collectSortingOrder = 200;

    private int spinStart;

    protected override void Awake()
    {
        base.Awake();
        spinStart = Random.Range(0, spinFrames.Length);
    }

    protected override void UpdateIdle()
    {
        if (spinFrames.Length > 0)
            SpriteRenderer.sprite = spinFrames[((int)(Age / frameTime) + spinStart) % spinFrames.Length];
    }

    protected override void Collect()
    {
        Wallet.AddRunGold(value);
        SpriteRenderer.sortingOrder = collectSortingOrder;
    }

    protected override void UpdateCollected()
    {
        transform.position = PlayerTarget;
        int frame = (int)(Age / frameTime);
        if (frame >= collectFrames.Length)
        {
            Destroy(gameObject);
            return;
        }

        SpriteRenderer.sprite = collectFrames[frame];
    }
}
