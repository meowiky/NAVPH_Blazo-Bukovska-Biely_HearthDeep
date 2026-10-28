using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMotor))]
public class PlayerInputHandler : MonoBehaviour
{
    private CharacterMotor motor;
    private InputAction moveAction;
    private InputAction jumpAction;

    private void Awake()
    {
        motor = GetComponent<CharacterMotor>();
        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
    }

    private void Update()
    {
        motor.SetMoveDirection(moveAction.ReadValue<Vector2>());

        if (jumpAction.WasPressedThisFrame())
            motor.Jump();
    }
}
