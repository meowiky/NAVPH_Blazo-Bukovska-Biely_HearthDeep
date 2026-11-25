using System.Collections.Generic;
using UnityEngine;

public class MeleeAttack : CharacterAttack
{
    [Header("Sword")]
    [SerializeField] private SwordData sword;
    [SerializeField] private int tier;
    [SerializeField] private CharacterLayer weaponLayer;

    [Header("Swing")]
    [SerializeField] private float arcAngle = 120f;
    [SerializeField] private Vector2 origin = new Vector2(0f, 0.3f);

    private readonly HashSet<Health> hitTargets = new HashSet<Health>();

    public int Tier
    {
        get => tier;
        set
        {
            tier = Mathf.Clamp(value, 0, sword.TierCount - 1);
            ApplyTier();
        }
    }

    protected override void Awake()
    {
        base.Awake();
        ApplyTier();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null)
                ApplyTier();
        };
    }
#endif

    protected override void Perform(Vector2 direction)
    {
        SwordTier current = sword.GetTier(tier);
        Vector2 center = (Vector2)transform.position + origin;
        Vector2 forward = Motor.FacingVector;

        hitTargets.Clear();
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, current.Reach))
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target.Team == OwnHealth.Team || !hitTargets.Add(target))
                continue;

            Vector2 toTarget = (Vector2)hit.bounds.center - center;
            if (Vector2.Angle(forward, toTarget) <= arcAngle * 0.5f)
                target.TakeDamage(Mathf.RoundToInt(current.Damage * OwnHealth.DamageMultiplier));
        }
    }

    private void ApplyTier()
    {
        if (sword != null && weaponLayer != null)
            weaponLayer.SetPart(sword.GetTier(tier).Look);
    }

    private void OnDrawGizmosSelected()
    {
        if (sword == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + origin, sword.GetTier(tier).Reach);
    }
}
