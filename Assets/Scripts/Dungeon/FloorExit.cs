using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class FloorExit : MonoBehaviour
{
    public enum ExitType { Down, Up }

    [SerializeField] private ExitType type;

    private InputAction interactAction;
    private bool playerInside;

    private void Awake()
    {
        interactAction = InputSystem.actions.FindAction("Player/Interact");
    }

    private void Update()
    {
        if (!playerInside || !interactAction.WasPressedThisFrame())
            return;

        playerInside = false;
        if (type == ExitType.Down)
            DungeonManager.Instance.GoDown();
        else
            DungeonManager.Instance.ReturnToVillage();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }
}
