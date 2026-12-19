using System.Collections.Generic;
using UnityEngine;

public class SoundEffects : MonoBehaviour
{
    private const int Voices = 12;
    private const float PitchVariation = 0.06f;
    private const float RepeatGap = 0.05f;

    private static SoundEffects instance;

    private readonly AudioSource[] sources = new AudioSource[Voices];
    private readonly Dictionary<AudioClip, float> lastPlayed = new();
    private int next;

    public static void Play(AudioClip clip)
    {
        if (clip == null)
            return;

        if (instance == null)
        {
            GameObject player = new("Sound Effects");
            DontDestroyOnLoad(player);
            instance = player.AddComponent<SoundEffects>();
        }

        instance.PlayClip(clip);
    }

    private void Awake()
    {
        for (int i = 0; i < Voices; i++)
        {
            sources[i] = gameObject.AddComponent<AudioSource>();
            sources[i].playOnAwake = false;
        }
    }

    private void PlayClip(AudioClip clip)
    {
        // the same clip started again in the same moment (three bombs, one swing hitting two enemies) would only get louder
        if (lastPlayed.TryGetValue(clip, out float time) && Time.unscaledTime - time < RepeatGap)
            return;

        lastPlayed[clip] = Time.unscaledTime;
        AudioSource source = sources[next];
        next = (next + 1) % Voices;
        source.clip = clip;
        source.pitch = 1f + Random.Range(-PitchVariation, PitchVariation);
        source.volume = VolumeSettings.Sfx;
        source.Play();
    }
}
