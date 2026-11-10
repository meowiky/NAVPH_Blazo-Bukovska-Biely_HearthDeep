using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(SortingGroup))]
public class CharacterSpriteAnimator : MonoBehaviour
{
    [SerializeField] private CharacterMotor motor;

    [Header("Walk")]
    [SerializeField] private int walkFrameCount = 8;
    [SerializeField] private float walkFrameTime = 0.1f;

    [Header("Attack")]
    [SerializeField] private float[] attackFrameTimes = { 0.1f, 0.2f, 0.08f, 0.1f };

    [Header("Hit flash")]
    [SerializeField] private float flashTime = 0.15f;
    [SerializeField] private float flashAlpha = 0.35f;

    private CharacterLayer[] layers;
    private Health health;
    private float walkTime;
    private float attackTime = -1f;
    private float flashRemaining;

    public float AttackDuration
    {
        get
        {
            float total = 0f;
            foreach (float frameTime in attackFrameTimes)
                total += frameTime;
            return total;
        }
    }

    private void Awake()
    {
        layers = GetComponentsInChildren<CharacterLayer>();
        if (motor == null)
            motor = GetComponentInParent<CharacterMotor>();
        health = GetComponentInParent<Health>();
    }

    private void OnEnable()
    {
        if (health != null)
            health.Damaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (health != null)
            health.Damaged -= OnDamaged;
    }

    public void PlayAttack()
    {
        attackTime = 0f;
    }

    private void LateUpdate()
    {
        CharacterAnimation animation = CharacterAnimation.Walk;
        int frame = 0;

        if (attackTime >= 0f)
        {
            attackTime += Time.deltaTime;
            frame = GetAttackFrame();
            if (frame >= 0)
                animation = CharacterAnimation.Attack;
            else
                attackTime = -1f;
        }

        if (animation == CharacterAnimation.Walk)
            frame = GetWalkFrame();

        flashRemaining -= Time.deltaTime;
        float alpha = flashRemaining > 0f ? flashAlpha : 1f;

        foreach (CharacterLayer layer in layers)
        {
            layer.Show(animation, motor.Facing, frame);
            layer.SetAlpha(alpha);
        }
    }

    private int GetWalkFrame()
    {
        if (!motor.IsMoving)
        {
            walkTime = 0f;
            return 0;
        }

        walkTime += Time.deltaTime;
        return (int)(walkTime / walkFrameTime) % walkFrameCount;
    }

    private int GetAttackFrame()
    {
        float elapsed = attackTime;
        for (int i = 0; i < attackFrameTimes.Length; i++)
        {
            if (elapsed < attackFrameTimes[i])
                return i;

            elapsed -= attackFrameTimes[i];
        }

        return -1;
    }

    private void OnDamaged(int amount)
    {
        flashRemaining = flashTime;
    }
}
