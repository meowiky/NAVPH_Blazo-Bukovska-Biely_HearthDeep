using UnityEngine;

[RequireComponent(typeof(Health))]
public class ElixirDrop : MonoBehaviour
{
    [SerializeField] private ElixirPickup pickupPrefab;
    [SerializeField, Range(0f, 1f)] private float chance = 0.05f;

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
        if (Random.value < chance)
            Instantiate(pickupPrefab, transform.position, Quaternion.identity, transform.parent);
    }
}
