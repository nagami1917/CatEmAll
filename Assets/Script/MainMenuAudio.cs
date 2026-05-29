using UnityEngine;

public class MainMenuAudio : MonoBehaviour
{
    public AudioClip mainMenuMusic;

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusic(mainMenuMusic);
        }
    }
}