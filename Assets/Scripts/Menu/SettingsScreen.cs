using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private TMP_Text masterValue;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private TMP_Text musicValue;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private TMP_Text sfxValue;

    [Header("Fullscreen")]
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Image fullscreenTrack;
    [SerializeField] private RectTransform fullscreenKnob;
    [SerializeField] private Color trackOn = new Color(0.25f, 0.55f, 0.3f);
    [SerializeField] private Color trackOff = new Color(0.35f, 0.33f, 0.32f);

    [SerializeField] private Button backButton;

    public event Action Closed;

    private void Awake()
    {
        masterSlider.onValueChanged.AddListener(value =>
        {
            VolumeSettings.SetMaster(value);
            masterValue.text = Percent(value);
        });
        musicSlider.onValueChanged.AddListener(value =>
        {
            VolumeSettings.SetMusic(value);
            musicValue.text = Percent(value);
        });
        sfxSlider.onValueChanged.AddListener(value =>
        {
            VolumeSettings.SetSfx(value);
            sfxValue.text = Percent(value);
        });
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        backButton.onClick.AddListener(() => Closed?.Invoke());
    }

    private void OnEnable()
    {
        masterSlider.SetValueWithoutNotify(VolumeSettings.Master);
        masterValue.text = Percent(VolumeSettings.Master);
        musicSlider.SetValueWithoutNotify(VolumeSettings.Music);
        musicValue.text = Percent(VolumeSettings.Music);
        sfxSlider.SetValueWithoutNotify(VolumeSettings.Sfx);
        sfxValue.text = Percent(VolumeSettings.Sfx);

        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        UpdateSwitch(Screen.fullScreen);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void SetFullscreen(bool on)
    {
        Screen.fullScreen = on;
        UpdateSwitch(on);
    }

    private void UpdateSwitch(bool on)
    {
        Vector2 side = new Vector2(on ? 1f : 0f, 0.5f);
        fullscreenKnob.anchorMin = side;
        fullscreenKnob.anchorMax = side;
        fullscreenKnob.pivot = side;
        fullscreenTrack.color = on ? trackOn : trackOff;
    }

    private static string Percent(float value) => $"{Mathf.RoundToInt(value * 100f)} %";
}
