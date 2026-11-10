using UnityEngine;

public class RoomDoor : MonoBehaviour
{
    [SerializeField] private GameObject wall;
    [SerializeField] private GameObject door;

    private bool connected;
    public void SetConnected(bool value)
    {
        connected = value;
        wall.SetActive(!connected);
        door.SetActive(false);
    }

    public void SetLocked(bool locked)
    {
        if (connected)
            door.SetActive(locked);
    }
}
