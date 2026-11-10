using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMotor))]
[RequireComponent(typeof(MeleeAttack))]
[RequireComponent(typeof(Health))]
public class PlayerInputHandler : MonoBehaviour
{
    private CharacterMotor motor;
    private MeleeAttack meleeAttack;
    private Health health;
    private InputAction moveAction;
    private InputAction attackAction;

    private void Awake()
    {
        motor = GetComponent<CharacterMotor>();
        meleeAttack = GetComponent<MeleeAttack>();
        health = GetComponent<Health>();
        moveAction = InputSystem.actions.FindAction("Player/Move");
        attackAction = InputSystem.actions.FindAction("Player/Attack");
    }

    private void Update()
    {
        if (health.IsDead)
        {
            motor.SetMoveDirection(Vector2.zero);
            return;
        }

        motor.SetMoveDirection(moveAction.ReadValue<Vector2>());

        if (attackAction.WasPressedThisFrame())
            meleeAttack.Attack(motor.FacingVector);
    }
}
