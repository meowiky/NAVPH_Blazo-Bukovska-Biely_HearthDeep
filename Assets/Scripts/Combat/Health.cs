using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private Team team;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invulnerableTime = 0.2f;
    [SerializeField] private bool destroyOnDeath = true;

    private float invulnerableUntil;

    public Team Team => team;
    public int MaxHealth => maxHealth;
    public int Current { get; private set; }
    public bool IsDead => Current <= 0;

    public event Action<int> Damaged;
    public event Action Changed;
    public event Action Died;

    private void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || Time.time < invulnerableUntil)
            return;

        int before = Current;
        Current = Mathf.Max(0, Current - amount);
        invulnerableUntil = Time.time + invulnerableTime;
        Damaged?.Invoke(before - Current);
        Changed?.Invoke();

        if (!IsDead)
            return;

        Died?.Invoke();
        if (destroyOnDeath)
            Destroy(gameObject);
    }
}
