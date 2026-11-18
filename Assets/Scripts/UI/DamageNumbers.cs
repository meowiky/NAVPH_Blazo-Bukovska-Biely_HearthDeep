using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageNumbers : MonoBehaviour
{
    [SerializeField] private DamagePopup popupPrefab;
    [SerializeField] private Color color = Color.yellow;
    [SerializeField] private Vector2 offset = new Vector2(0f, 0.9f);

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Damaged += Spawn;
    }

    private void OnDisable()
    {
        health.Damaged -= Spawn;
    }

    private void Spawn(int amount)
    {
        Vector2 position = (Vector2)transform.position + offset + new Vector2(Random.Range(-0.15f, 0.15f), 0f);
        DamagePopup popup = Instantiate(popupPrefab, position, Quaternion.identity);
        popup.Show(amount, color);
    }
}
