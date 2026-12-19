using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    private const float FadeTime = 1.5f;

    private static MusicPlayer instance;

    private AudioSource current;
    private AudioSource previous;
    private float currentLevel;
    private float previousLevel;

    public static void Play(AudioClip clip)
    {
        if (instance == null)
        {
            GameObject player = new("Music Player");
            DontDestroyOnLoad(player);
            instance = player.AddComponent<MusicPlayer>();
        }

        instance.Switch(clip);
    }

    private void Awake()
    {
        current = CreateSource();
        previous = CreateSource();
    }

    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = 0f;
        return source;
    }

    private void Switch(AudioClip clip)
    {
        if (current.clip == clip)
            return;

        (current, previous) = (previous, current);
        previousLevel = currentLevel;
        currentLevel = 0f;

        current.Stop();
        current.clip = clip;
        if (clip != null)
            current.Play();
    }

    private void Update()
    {
        float step = Time.unscaledDeltaTime / FadeTime;
        currentLevel = Mathf.MoveTowards(currentLevel, 1f, step);
        previousLevel = Mathf.MoveTowards(previousLevel, 0f, step);
        if (previousLevel == 0f && previous.isPlaying)
            previous.Stop();

        current.volume = currentLevel * VolumeSettings.Music;
        previous.volume = previousLevel * VolumeSettings.Music;
    }
}
