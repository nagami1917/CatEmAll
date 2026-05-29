using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHP = 100;
    public int currentHP;

    [Header("UI")]
    public Slider hpSlider;
    public TMP_Text hpCountText;

    [Header("Camera")]
    public CinemachineCamera virtualCamera;
    public CinemachineConfiner2D confiner;

    [Header("Respawn")]
    public Transform respawnPoint;

    void Start()
    {
        currentHP = maxHP;
        hpSlider.maxValue = maxHP;
        hpSlider.value = currentHP;
        UpdateHPUI();
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0)
            currentHP = 0;
        UpdateHPUI();
        if (currentHP <= 0)
        {
            Die();
        }
    }

    // ── Added for leveling system ──────────────────────────────
    /// <summary>
    /// Called by PlayerLevelSystem when the player levels up.
    /// Increases max HP and also heals the player by the difference.
    /// </summary>
    public void SetMaxHealth(int newMaxHP)
    {
        int difference = newMaxHP - maxHP;   // how much HP was gained
        maxHP = newMaxHP;
        currentHP += difference;             // heal player by the gained amount on level up
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        // Update the slider max value too
        if (hpSlider != null)
            hpSlider.maxValue = maxHP;

        UpdateHPUI();
    }
    public void Heal(int amount)
    {
        currentHP = Mathf.Clamp(currentHP + amount, 0, maxHP);
        UpdateHPUI();
    }
    // ──────────────────────────────────────────────────────────

    void UpdateHPUI()
    {
        if (hpSlider != null)
        {
            hpSlider.value = currentHP;
        }
        if (hpCountText != null)
        {
            hpCountText.text = currentHP + " / " + maxHP;
        }
    }

    void Die()
    {
        Debug.Log("Player Died!");
        Vector3 oldPosition = transform.position;

        // Reset HP
        currentHP = maxHP;

        // Respawn player
        if (respawnPoint != null)
        {
            transform.position = respawnPoint.position;
        }

        UpdateHPUI();

        // Reset Cinemachine properly
        if (virtualCamera != null)
        {
            virtualCamera.Follow = transform;
            virtualCamera.OnTargetObjectWarped(
                transform,
                transform.position - oldPosition
            );
            virtualCamera.PreviousStateIsValid = false;
        }

        // Refresh confiner
        if (confiner != null)
        {
            confiner.InvalidateBoundingShapeCache();
        }
    }

}