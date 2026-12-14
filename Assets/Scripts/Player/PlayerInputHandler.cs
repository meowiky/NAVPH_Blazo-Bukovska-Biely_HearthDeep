using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(MeleeAttack))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(ElixirDrinker))]
public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private DashTrail dashTrail;
    [SerializeField] private float dashTrailOffset = 0.5f;

    private CharacterMotor motor;
    private MeleeAttack meleeAttack;
    private Health health;
    private ElixirDrinker elixirDrinker;
    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction elixirAction;
    private InputAction dashAction;

    private void Awake()
    {
        motor = GetComponent<CharacterMotor>();
        meleeAttack = GetComponent<MeleeAttack>();
        health = GetComponent<Health>();
        elixirDrinker = GetComponent<ElixirDrinker>();
        moveAction = InputSystem.actions.FindAction("Player/Move");
        attackAction = InputSystem.actions.FindAction("Player/Attack");
        elixirAction = InputSystem.actions.FindAction("Player/Elixir");
        dashAction = InputSystem.actions.FindAction("Player/Dash");
    }

    private void Update()
    {
        // dead or paused (pause menu, run summary)
        if (health.IsDead || Time.timeScale == 0f)
        {
            motor.SetMoveDirection(Vector2.zero);
            return;
        }

        Vector2 input = moveAction.ReadValue<Vector2>();
        motor.SetMoveDirection(input);

        // dash where the player is walking, or where it faces
        if (dashAction.WasPressedThisFrame())
        {
            Vector2 direction = input.sqrMagnitude > 0.01f ? input : motor.FacingVector;
            if (motor.TryDash(direction))
            {
                health.SetInvulnerable(motor.DashDuration);
                // smoke spawn behind the player and goes the opposite direction than the dash
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Vector3 behind = -(Vector3)direction.normalized * dashTrailOffset;
                Instantiate(dashTrail, transform.position + Vector3.up * 0.3f + behind, Quaternion.Euler(0f, 0f, angle));
            }
        }

        if (attackAction.WasPressedThisFrame())
            meleeAttack.Attack(motor.FacingVector);

        if (elixirAction.WasPressedThisFrame())
            elixirDrinker.TryDrink();
    }
}
