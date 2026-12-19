using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingWindow : MonoBehaviour
{
    private static BuildingWindow current;
    private static int escapeFrame = -1;

    public static bool EscapeHandled => current != null || escapeFrame == Time.frameCount;

    public void Open()
    {
        if (current != null && current != this)
            current.Close();

        current = this;
        gameObject.SetActive(true);
    }

    public void Close()
    {
        if (current == this)
            current = null;

        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            escapeFrame = Time.frameCount;
            Close();
        }
    }

    private void OnDestroy()
    {
        if (current == this)
            current = null;
    }
}
