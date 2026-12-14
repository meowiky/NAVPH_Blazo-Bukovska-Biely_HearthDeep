using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class CharacterMotor : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 12f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 0.6f;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private Vector2 dashDirection;
    private float dashUntil;
    private float nextDash;
    private Vector2 knockbackVelocity;
    private float knockbackUntil;

    public FacingDirection Facing { get; private set; } = FacingDirection.Down;
    public bool IsMoving => IsDashing || moveDirection.sqrMagnitude > 0.01f;
    public bool IsDashing => Time.time < dashUntil;
    public float DashDuration => dashDuration;
    public bool IsLocked { get; private set; }
    public float SpeedMultiplier { get; set; } = 1f;

    public Vector2 FacingVector => Facing switch
    {
        FacingDirection.Up => Vector2.up,
        FacingDirection.Right => Vector2.right,
        FacingDirection.Left => Vector2.left,
        _ => Vector2.down
    };

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    public void SetMoveDirection(Vector2 direction)
    {
        moveDirection = IsLocked ? Vector2.zero : Vector2.ClampMagnitude(direction, 1f);
        if (moveDirection.sqrMagnitude > 0.01f)
            Facing = ToFacing(moveDirection);
    }

    // short dash, returns false while on cooldown
    public bool TryDash(Vector2 direction)
    {
        if (IsLocked || Time.time < nextDash || direction.sqrMagnitude < 0.01f)
            return false;

        dashDirection = direction.normalized;
        dashUntil = Time.time + dashDuration;
        nextDash = Time.time + dashCooldown;
        Facing = ToFacing(dashDirection);
        return true;
    }

    public void Face(Vector2 direction)
    {
        if (!IsLocked && direction.sqrMagnitude > 0.01f)
            Facing = ToFacing(direction);
    }

    public void SetLocked(bool locked)
    {
        IsLocked = locked;
        if (locked)
            moveDirection = Vector2.zero;
    }

    public void Knockback(Vector2 velocity, float duration)
    {
        knockbackVelocity = velocity;
        knockbackUntil = Time.time + duration;
    }

    private void FixedUpdate()
    {
        if (IsDashing)
            rb.linearVelocity = dashDirection * dashSpeed;
        else if (Time.time < knockbackUntil)
            rb.linearVelocity = knockbackVelocity;
        else
            rb.linearVelocity = moveDirection * moveSpeed * SpeedMultiplier;
    }

    private static FacingDirection ToFacing(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            return direction.x > 0f ? FacingDirection.Right : FacingDirection.Left;

        return direction.y > 0f ? FacingDirection.Up : FacingDirection.Down;
    }
}
