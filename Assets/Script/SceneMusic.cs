using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    public AudioClip sceneMusic;

    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager missing!");
            return;
        }

        AudioManager.Instance.SetMusic(sceneMusic);
    }
}