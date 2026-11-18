using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private Image fill;
    [SerializeField] private TMP_Text label;

    private Health health;

    private void Awake()
    {
        health = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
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
        fill.fillAmount = (float)health.Current / health.MaxHealth;
        label.text = $"{health.Current} / {health.MaxHealth}";
    }
}
