using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public Slider musicSlider;

    void Start()
    {
        // Set slider to current saved volume
        musicSlider.value = AudioManager.Instance.GetMusicVolume();

        // Listen for changes
        musicSlider.onValueChanged.AddListener(ChangeVolume);
    }

    void ChangeVolume(float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
    }
}