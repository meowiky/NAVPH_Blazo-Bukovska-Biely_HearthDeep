using UnityEngine;

[RequireComponent(typeof(Health))]
public class ElixirDrinker : MonoBehaviour
{
    [SerializeField, Range(1, 100)] private int healPercent = 40;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    public bool TryDrink()
    {
        if (health.IsDead || health.Current >= health.MaxHealth || !Elixirs.TryUseCarried())
            return false;

        health.Heal(Mathf.CeilToInt(health.MaxHealth * healPercent / 100f));
        return true;
    }
}
