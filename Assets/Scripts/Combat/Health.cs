using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private Team team;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invulnerableTime = 0.2f;
    [SerializeField] private bool destroyOnDeath = true;
    [SerializeField, Range(0, 100)] private int damageReduction;
    [SerializeField] private AudioClip hurtSound;

    private float invulnerableUntil;

    public Team Team => team;
    public int MaxHealth => maxHealth;
    public int DamageReduction => damageReduction;
    public int Current { get; private set; }
    public float DamageMultiplier { get; set; } = 1f;
    public bool IsDead => Current <= 0;

    public event Action<int> Damaged;
    public event Action<int> Healed;
    public event Action Changed;
    public event Action Died;

    private void Awake()
    {
        Current = maxHealth;
    }

    public void SetMaxHealth(int value)
    {
        maxHealth = Mathf.Max(1, value);
        Current = maxHealth;
        Changed?.Invoke();
    }

    public void SetInvulnerable(float seconds)
    {
        invulnerableUntil = Time.time + seconds;
    }

    public void SetDamageReduction(int percent)
    {
        damageReduction = Mathf.Clamp(percent, 0, 100);
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        int before = Current;
        Current = Mathf.Min(maxHealth, Current + amount);
        if (Current == before)
            return;

        Healed?.Invoke(Current - before);
        Changed?.Invoke();
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || Time.time < invulnerableUntil)
            return;

        if (damageReduction > 0)
            amount = Mathf.Max(1, Mathf.RoundToInt(amount * (100 - damageReduction) / 100f));

        int before = Current;
        Current = Mathf.Max(0, Current - amount);
        invulnerableUntil = Time.time + invulnerableTime;
        SoundEffects.Play(hurtSound);
        Damaged?.Invoke(before - Current);
        Changed?.Invoke();

        if (!IsDead)
            return;

        Died?.Invoke();
        if (destroyOnDeath)
            Destroy(gameObject);
    }
}
