using UnityEngine;

[RequireComponent(typeof(Health))]
public class GoldDrop : MonoBehaviour
{
    [SerializeField] private GoldPickup pickupPrefab;
    [SerializeField] private int minGold = 1;
    [SerializeField] private int maxGold = 2;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Died += Drop;
    }

    private void OnDisable()
    {
        health.Died -= Drop;
    }

    private void Drop()
    {
        float multiplier = DungeonManager.Instance != null ? DungeonManager.Instance.GoldMultiplier : 1f;
        int count = Mathf.CeilToInt(Random.Range(minGold, maxGold + 1) * multiplier);
        for (int i = 0; i < count; i++)
            Instantiate(pickupPrefab, transform.position, Quaternion.identity, transform.parent);
    }
}
