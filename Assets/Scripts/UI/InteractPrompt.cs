using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractPrompt : MonoBehaviour
{
    [SerializeField] private TextMeshPro promptPrefab;
    [SerializeField] private string action = "Open";
    [SerializeField] private Vector2 offset = new(0f, 1.5f);

    private TextMeshPro prompt;

    public void Show(bool visible)
    {
        if (prompt == null)
        {
            if (!visible)
                return;

            prompt = Instantiate(promptPrefab, transform);
            prompt.transform.localPosition = offset;
            prompt.text = $"[{KeyName()}] {action}";
        }

        if (prompt.gameObject.activeSelf != visible)
            prompt.gameObject.SetActive(visible);
    }

    private static string KeyName()
    {
        InputAction interact = InputSystem.actions.FindAction("Player/Interact");
        return interact.GetBindingDisplayString(InputBinding.MaskByGroup("Keyboard&Mouse"));
    }
}
