using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
public class CharacterMotor : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Jump")]
    [SerializeField] private float jumpDuration = 0.62f;
    [SerializeField] private float jumpHeight = 0.3f;
    [SerializeField] private Transform visual;

    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private float jumpElapsed;

    public FacingDirection Facing { get; private set; } = FacingDirection.Down;
    public bool IsMoving => moveDirection.sqrMagnitude > 0.01f;
    public bool IsJumping { get; private set; }
    public float JumpProgress => IsJumping ? jumpElapsed / jumpDuration : 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (visual == null)
            visual = GetComponentInChildren<SpriteRenderer>().transform;
    }

    public void SetMoveDirection(Vector2 direction)
    {
        moveDirection = Vector2.ClampMagnitude(direction, 1f);
        if (IsMoving)
            Facing = ToFacing(moveDirection);
    }

    public void Jump()
    {
        if (IsJumping)
            return;

        IsJumping = true;
        jumpElapsed = 0f;
    }

    private void Update()
    {
        UpdateJump();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveDirection * moveSpeed;
    }

    private void UpdateJump()
    {
        if (!IsJumping)
            return;

        jumpElapsed += Time.deltaTime;
        if (jumpElapsed >= jumpDuration)
            IsJumping = false;

        float height = IsJumping ? Mathf.Sin(JumpProgress * Mathf.PI) * jumpHeight : 0f;
        visual.localPosition = new Vector3(0f, height, 0f);
    }

    private static FacingDirection ToFacing(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            return direction.x > 0f ? FacingDirection.Right : FacingDirection.Left;

        return direction.y > 0f ? FacingDirection.Up : FacingDirection.Down;
    }
}
