using UnityEngine;
using TMPro;

public class CoinHUDController : MonoBehaviour
{
    public TMP_Text coinText;
    private CoinSystem coinSystem;

    void Start()
    {
        coinSystem = Object.FindFirstObjectByType<CoinSystem>();
        Debug.Log("CoinSystem found: " + (coinSystem != null));

        if (coinSystem != null)
            coinSystem.OnCoinsChanged.AddListener(UpdateDisplay);

        // Force update immediately
        UpdateDisplay(coinSystem != null ? coinSystem.Coins : 0);
    }

    void Update()
    {
        // Force update every frame as backup
        if (coinSystem != null)
            UpdateDisplay(coinSystem.Coins);
    }

    void UpdateDisplay(int amount)
    {
        if (coinText != null)
            coinText.text = "Coins: " + amount;
        else
            Debug.LogWarning("CoinText is NULL!");
    }
}