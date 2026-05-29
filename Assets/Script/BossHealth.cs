using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHP = 4000;
    public int currentHP;

    [Header("Boss HUD")]
    public GameObject bossHUDPanel;
    public Slider bossHPSlider;
    public TMPro.TMP_Text bossNameText;
    public TMPro.TMP_Text bossHPText;

    [Header("Detection")]
    public float hudShowRange = 10f;

    [Header("Rewards")]
    public float xpReward = 500f;
    public int coinReward = 50;

    private bool isDead = false;
    private Transform player;

    void Start()
    {
        currentHP = maxHP;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (bossHPSlider != null)
        {
            bossHPSlider.maxValue = maxHP;
            bossHPSlider.value = currentHP;
        }

        if (bossNameText != null)
            bossNameText.text = "Rambo Rat";

        // Hide HUD at start
        if (bossHUDPanel != null)
            bossHUDPanel.SetActive(false);

        UpdateHUD();
    }

    void Update()
    {
        if (isDead || player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        // Show HUD when player is close
        if (bossHUDPanel != null)
            bossHUDPanel.SetActive(dist <= hudShowRange);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHP -= amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        UpdateHUD();

        if (currentHP <= 0)
            Die();
    }

    void UpdateHUD()
    {
        if (bossHPSlider != null)
            bossHPSlider.value = currentHP;

        if (bossHPText != null)
            bossHPText.text = currentHP + " / " + maxHP;
    }

    void Die()
    {
        isDead = true;

        PlayerLevelSystem levelSystem = Object.FindFirstObjectByType<PlayerLevelSystem>();
        if (levelSystem != null)
            levelSystem.GainXP(xpReward);

        if (CoinSystem.Instance != null)
            CoinSystem.Instance.AddCoins(coinReward);

        if (bossHUDPanel != null)
            bossHUDPanel.SetActive(false);

        Debug.Log("[Boss] Rambo Rat defeated!");
        Destroy(gameObject, 0.5f);
    }

    public bool IsDead() => isDead;
    public float HPPercent() => (float)currentHP / maxHP;
}