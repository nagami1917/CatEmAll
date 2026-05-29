using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource musicSource;

    [Header("Default Music")]
    public AudioClip mainMenuMusic;

    private const string MUSIC_VOLUME_KEY = "MusicVolume";

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load saved volume
        float savedVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);

        SetMusicVolume(savedVolume);
    }

    // Change music
    public void SetMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null)
            return;

        // Prevent replaying same music
        if (musicSource.clip == clip)
            return;

        musicSource.clip = clip;
        musicSource.Play();
    }

    // Volume control
    public void SetMusicVolume(float value)
    {
        if (musicSource == null)
            return;

        musicSource.volume = value;

        PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, value);
        PlayerPrefs.Save();
    }

    public float GetMusicVolume()
    {
        return musicSource.volume;
    }
}