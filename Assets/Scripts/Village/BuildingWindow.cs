using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingWindow : MonoBehaviour
{
    private static BuildingWindow current;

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
            Close();
    }

    private void OnDestroy()
    {
        if (current == this)
            current = null;
    }
}
