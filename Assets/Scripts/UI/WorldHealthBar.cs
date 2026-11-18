using UnityEngine;

public class WorldHealthBar : MonoBehaviour
{
    [SerializeField] private Transform fill;

    private Health health;

    private void Awake()
    {
        health = GetComponentInParent<Health>();
    }

    private void OnEnable()
    {
        health.Changed += Refresh;
    }

    private void OnDisable()
    {
        health.Changed -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        fill.localScale = new Vector3((float)health.Current / health.MaxHealth, 1f, 1f);
    }
}
