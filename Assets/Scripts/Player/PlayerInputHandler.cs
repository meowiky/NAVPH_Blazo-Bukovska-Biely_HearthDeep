using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterMotor))]
public class PlayerInputHandler : MonoBehaviour
{
    private CharacterMotor motor;
    private InputAction moveAction;

    private void Awake()
    {
        motor = GetComponent<CharacterMotor>();
        moveAction = InputSystem.actions.FindAction("Player/Move");
    }

    private void Update()
    {
        motor.SetMoveDirection(moveAction.ReadValue<Vector2>());
    }
}
