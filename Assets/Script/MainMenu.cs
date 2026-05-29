using UnityEngine;

public class MainMenuMusic : MonoBehaviour
{
    void Start()
    {
        AudioManager.Instance.SetMusic(
            AudioManager.Instance.mainMenuMusic
        );
    }
}