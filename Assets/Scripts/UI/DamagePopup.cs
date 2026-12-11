using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.7f;
    [SerializeField] private float riseSpeed = 1f;

    private TextMeshPro text;
    private Color color;
    private float age;

    private void Awake()
    {
        text = GetComponent<TextMeshPro>();
    }

    public void Show(int amount, Color newColor)
    {
        Show(amount.ToString(), newColor);
    }

    public void Show(string value, Color newColor)
    {
        color = newColor;
        text.text = value;
        text.color = color;
    }

    private void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * (riseSpeed * Time.deltaTime);

        color.a = Mathf.Clamp01((lifetime - age) / (lifetime * 0.5f));
        text.color = color;

        if (age >= lifetime)
            Destroy(gameObject);
    }
}
