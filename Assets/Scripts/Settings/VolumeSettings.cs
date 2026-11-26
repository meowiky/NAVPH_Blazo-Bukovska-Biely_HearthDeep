using System;
using UnityEngine;

public static class VolumeSettings
{
    public const float DefaultVolume = 0.8f;

    private const string MasterKey = "volume.master";
    private const string MusicKey = "volume.music";
    private const string SfxKey = "volume.sfx";

    public static float Master { get; private set; } = DefaultVolume;
    public static float Music { get; private set; } = DefaultVolume;
    public static float Sfx { get; private set; } = DefaultVolume;

    public static event Action Changed;

    public static void SetMaster(float value)
    {
        Master = Store(MasterKey, value);
        AudioListener.volume = Master;
        Changed?.Invoke();
    }

    public static void SetMusic(float value)
    {
        Music = Store(MusicKey, value);
        Changed?.Invoke();
    }

    public static void SetSfx(float value)
    {
        Sfx = Store(SfxKey, value);
        Changed?.Invoke();
    }

    private static float Store(string key, float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(key, value);
        return value;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetVolume()
    {
        Changed = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void LoadVolume()
    {
        Master = PlayerPrefs.GetFloat(MasterKey, DefaultVolume);
        Music = PlayerPrefs.GetFloat(MusicKey, DefaultVolume);
        Sfx = PlayerPrefs.GetFloat(SfxKey, DefaultVolume);
        AudioListener.volume = Master;
    }
}
