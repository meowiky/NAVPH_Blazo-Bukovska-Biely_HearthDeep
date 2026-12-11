using UnityEngine;

[RequireComponent(typeof(Health))]
public class DamageNumbers : MonoBehaviour
{
    [SerializeField] private DamagePopup popupPrefab;
    [SerializeField] private Color color = Color.yellow;
    [SerializeField] private Color healColor = new(0.45f, 0.9f, 0.35f);
    [SerializeField] private Vector2 offset = new Vector2(0f, 0.9f);

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.Damaged += SpawnDamage;
        health.Healed += SpawnHeal;
    }

    private void OnDisable()
    {
        health.Damaged -= SpawnDamage;
        health.Healed -= SpawnHeal;
    }

    private void SpawnDamage(int amount)
    {
        Spawn(amount.ToString(), color);
    }

    private void SpawnHeal(int amount)
    {
        Spawn("+" + amount, healColor);
    }

    private void Spawn(string value, Color popupColor)
    {
        Vector2 position = (Vector2)transform.position + offset + new Vector2(Random.Range(-0.15f, 0.15f), 0f);
        DamagePopup popup = Instantiate(popupPrefab, position, Quaternion.identity);
        popup.Show(value, popupColor);
    }
}
