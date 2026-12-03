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

    [Header("Knockback")]
    [SerializeField] private float knockbackSpeed = 5f;
    [SerializeField] private float knockbackTime = 0.15f;

    private readonly HashSet<Health> hitTargets = new HashSet<Health>();
    private CapsuleCollider2D body;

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
        body = GetComponent<CapsuleCollider2D>();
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
        Vector2 bodyCenter = body.bounds.center;
        Vector2 forward = Motor.FacingVector;

        hitTargets.Clear();
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, current.Reach))
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target.Team == OwnHealth.Team || !hitTargets.Add(target))
                continue;

            Vector2 toTarget = (Vector2)hit.bounds.center - bodyCenter;
            if (Vector2.Angle(forward, toTarget) > arcAngle * 0.5f)
                continue;

            target.TakeDamage(Mathf.RoundToInt(current.Damage * OwnHealth.DamageMultiplier));
            CharacterMotor targetMotor = target.GetComponent<CharacterMotor>();
            if (targetMotor != null && knockbackSpeed > 0f)
                targetMotor.Knockback(toTarget.normalized * knockbackSpeed, knockbackTime);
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
