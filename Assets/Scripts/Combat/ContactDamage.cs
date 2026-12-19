using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(CharacterMotor))]
public class ContactDamage : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float cooldown = 1f;
    [SerializeField] private AudioClip hitSound;

    [Header("Bounce back after a hit")]
    [SerializeField] private float bounceSpeed = 4f;
    [SerializeField] private float bounceTime = 0.2f;

    private Health health;
    private CharacterMotor motor;
    private CharacterSpriteAnimator animator;
    private float nextHitTime;

    private void Awake()
    {
        health = GetComponent<Health>();
        motor = GetComponent<CharacterMotor>();
        animator = GetComponentInChildren<CharacterSpriteAnimator>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (health.IsDead || Time.time < nextHitTime)
            return;

        Health target = collision.collider.GetComponentInParent<Health>();
        if (target == null || target.Team == health.Team)
            return;

        SoundEffects.Play(hitSound);
        target.TakeDamage(Mathf.RoundToInt(damage * health.DamageMultiplier));
        nextHitTime = Time.time + cooldown;

        Vector2 away = transform.position - target.transform.position;
        motor.Knockback(away.normalized * bounceSpeed, bounceTime);
        if (animator != null)
            animator.PlayAttack();
    }
}
