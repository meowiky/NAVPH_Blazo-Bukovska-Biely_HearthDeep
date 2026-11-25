using UnityEngine;

[RequireComponent(typeof(Health))]
public class ContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float cooldown = 1f;

    private Health health;
    private CharacterSpriteAnimator animator;
    private float nextHitTime;

    private void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponentInChildren<CharacterSpriteAnimator>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (health.IsDead || Time.time < nextHitTime)
            return;

        Health target = collision.collider.GetComponentInParent<Health>();
        if (target == null || target.Team == health.Team)
            return;

        target.TakeDamage(Mathf.RoundToInt(damage * health.DamageMultiplier));
        nextHitTime = Time.time + cooldown;
        if (animator != null)
            animator.PlayAttack();
    }
}
