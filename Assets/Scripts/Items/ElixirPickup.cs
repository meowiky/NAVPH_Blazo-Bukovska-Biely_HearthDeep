using UnityEngine;

public class ElixirPickup : Pickup
{
    [SerializeField] private float collectTime = 0.35f;
    [SerializeField] private float collectRise = 0.6f;
    [SerializeField] private int collectSortingOrder = 200;

    protected override void Collect()
    {
        Elixirs.AddCarried(1);
        SpriteRenderer.sortingOrder = collectSortingOrder;
    }

    protected override void UpdateCollected()
    {
        float t = Age / collectTime;
        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = PlayerTarget + Vector3.up * (collectRise * t);
        Color color = SpriteRenderer.color;
        color.a = 1f - t;
        SpriteRenderer.color = color;
    }
}
