using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Handles player XP, leveling up, and health scaling.
/// Attach this to your Player GameObject alongside PlayerHealth.
/// </summary>
public class PlayerLevelSystem : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int maxLevel = 50;

    [Header("XP Settings")]
    [SerializeField] private float baseXPToLevel = 100f;   // XP needed for level 1→2
    [SerializeField] private float xpScalingFactor = 1.4f; // Each level needs 40% more XP

    [Header("Health Per Level")]
    [SerializeField] private int healthPerLevel = 15;      // Max HP added each level up

    // Events — LevelHUDController listens to these
    public UnityEvent<int> OnLevelUp;
    public UnityEvent<float, float> OnXPChanged;

    // Reference to your PlayerHealth script
    private PlayerHealth playerHealth;

    private float currentXP = 0f;
    private float xpToNextLevel;

    // Public read-only for the HUD
    public int CurrentLevel => currentLevel;
    public float CurrentXP => currentXP;
    public float XPToNextLevel => xpToNextLevel;
    public float XPProgress => currentXP / xpToNextLevel; // 0.0→1.0 for XP bar

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        xpToNextLevel = CalculateXPForLevel(currentLevel);
    }

    private void Start()
    {
        // Sync health slider max value to match starting level
        if (playerHealth != null)
            playerHealth.SetMaxHealth(GetMaxHealthForLevel(currentLevel));

        OnXPChanged?.Invoke(currentXP, xpToNextLevel);
    }

    // ── Call this from EnemyXPDrop when an enemy dies ─────────
    public void GainXP(float amount)
    {
        Debug.Log("GainXP called with: " + amount); // ADD THIS
        if (currentLevel >= maxLevel) return;

        currentXP += amount;
        OnXPChanged?.Invoke(currentXP, xpToNextLevel);

        // Loop handles gaining multiple levels from one big XP drop
        while (currentXP >= xpToNextLevel && currentLevel < maxLevel)
        {
            currentXP -= xpToNextLevel;
            LevelUp();
        }

        if (currentLevel >= maxLevel)
            currentXP = 0f;
    }

    // ── Runs when a level up threshold is crossed ──────────────
    private void LevelUp()
    {
        currentLevel++;
        xpToNextLevel = CalculateXPForLevel(currentLevel);

        // Increase max HP via SetMaxHealth in PlayerHealth
        if (playerHealth != null)
            playerHealth.SetMaxHealth(GetMaxHealthForLevel(currentLevel));

        Debug.Log($"[LevelSystem] Level Up! Now LV.{currentLevel} — Max HP: {GetMaxHealthForLevel(currentLevel)}");

        OnLevelUp?.Invoke(currentLevel);
    }

    // ── XP curve: each level needs 40% more than the last ──────
    private float CalculateXPForLevel(int level)
    {
        return Mathf.Round(baseXPToLevel * Mathf.Pow(xpScalingFactor, level - 1));
    }

    // ── Max HP for any given level ─────────────────────────────
    public int GetMaxHealthForLevel(int level)
    {
        // Uses the starting maxHP from PlayerHealth as the base
        int baseHP = playerHealth != null ? playerHealth.maxHP : 100;
        return baseHP + (healthPerLevel * (level - 1));
    }

    // ── Save / Load (optional) ─────────────────────────────────
    public void SaveData()
    {
        PlayerPrefs.SetInt("PlayerLevel", currentLevel);
        PlayerPrefs.SetFloat("PlayerXP", currentXP);
        PlayerPrefs.Save();
    }

    public void LoadData()
    {
        currentLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
        currentXP = PlayerPrefs.GetFloat("PlayerXP", 0f);
        xpToNextLevel = CalculateXPForLevel(currentLevel);

        if (playerHealth != null)
            playerHealth.SetMaxHealth(GetMaxHealthForLevel(currentLevel));

        OnXPChanged?.Invoke(currentXP, xpToNextLevel);
    }
    public void SetLevelAndXP(int level, float xp)
    {
        currentLevel = Mathf.Clamp(level, 1, maxLevel);
        currentXP = xp;
        xpToNextLevel = CalculateXPForLevel(currentLevel);

        if (playerHealth != null)
            playerHealth.SetMaxHealth(GetMaxHealthForLevel(currentLevel));

        OnXPChanged?.Invoke(currentXP, xpToNextLevel);
        OnLevelUp?.Invoke(currentLevel);

        Debug.Log($"[LevelSystem] Loaded: LV.{currentLevel} | XP: {currentXP}");
    }
}