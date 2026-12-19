using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(Health))]
public abstract class CharacterAttack : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float actionDelay = 0.3f;

    [Header("Sound")]
    [SerializeField] private AudioClip attackSound;

    private CharacterSpriteAnimator animator;

    protected CharacterMotor Motor { get; private set; }
    protected Health OwnHealth { get; private set; }

    public bool IsAttacking { get; private set; }

    protected virtual void Awake()
    {
        Motor = GetComponent<CharacterMotor>();
        OwnHealth = GetComponent<Health>();
        animator = GetComponentInChildren<CharacterSpriteAnimator>();
    }

    public void Attack(Vector2 direction)
    {
        if (IsAttacking || OwnHealth.IsDead)
            return;

        Motor.Face(direction);
        StartCoroutine(Run(direction));
    }

    protected abstract void Perform(Vector2 direction);

    private IEnumerator Run(Vector2 direction)
    {
        IsAttacking = true;
        Motor.SetLocked(true);
        animator.PlayAttack();

        yield return new WaitForSeconds(actionDelay);
        SoundEffects.Play(attackSound);
        Perform(direction);

        yield return new WaitForSeconds(Mathf.Max(0f, animator.AttackDuration - actionDelay));
        Motor.SetLocked(false);
        IsAttacking = false;
    }
}
