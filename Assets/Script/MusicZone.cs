using UnityEngine;

public class MusicZone : MonoBehaviour
{
    [Header("Music To Play")]
    public AudioClip zoneMusic;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager missing!");
            return;
        }

        if (zoneMusic == null)
        {
            Debug.LogError("Zone music missing!");
            return;
        }

        AudioManager.Instance.SetMusic(zoneMusic);
    }
}