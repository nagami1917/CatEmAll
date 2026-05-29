using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public Slider musicSlider;
    public GameObject settingsPanel;

    private void Start()
    {
        if (AudioManager.Instance == null)
        {
            Debug.LogError("AudioManager missing!");
            return;
        }

        // Set slider to saved volume
        musicSlider.SetValueWithoutNotify(
            AudioManager.Instance.GetMusicVolume()
        );

        // Listen for slider changes
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
    }

    private void OnEnable()
    {
        if (AudioManager.Instance != null)
        {
            musicSlider.SetValueWithoutNotify(
                AudioManager.Instance.GetMusicVolume()
            );
        }
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void SetMusicVolume(float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
    }
}