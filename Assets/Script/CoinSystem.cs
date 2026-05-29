using UnityEngine;
using UnityEngine.Events;

public class CoinSystem : MonoBehaviour
{
    [Header("Coins")]
    [SerializeField] private int coins = 0;

    public UnityEvent<int> OnCoinsChanged;

    public int Coins => coins;

    public static CoinSystem Instance;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        OnCoinsChanged?.Invoke(coins);
        Debug.Log($"[Coins] +{amount} | Total: {coins}");
    }

    public bool SpendCoins(int amount)
    {
        if (coins < amount)
        {
            Debug.Log("[Coins] Not enough coins!");
            return false;
        }
        coins -= amount;
        OnCoinsChanged?.Invoke(coins);
        Debug.Log($"[Coins] -{amount} | Total: {coins}");
        return true;
    }

    public void SaveCoins()
    {
        PlayerPrefs.SetInt("PlayerCoins", coins);
        PlayerPrefs.Save();
    }

    public void LoadCoins()
    {
        coins = PlayerPrefs.GetInt("PlayerCoins", 0);
        OnCoinsChanged?.Invoke(coins);
    }
}