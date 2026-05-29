using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class LevelHUDController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider xpBar;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI xpText;

    [Header("Level Up Popup (optional)")]
    [SerializeField] private GameObject levelUpPopup;
    [SerializeField] private TextMeshProUGUI levelUpText;
    [SerializeField] private float popupDuration = 2.5f;

    [Header("XP Bar Animation")]
    [SerializeField] private float barFillSpeed = 3f;

    private PlayerLevelSystem levelSystem;
    private float targetXPFill = 0f;

    private void Start()
    {
        levelSystem = Object.FindFirstObjectByType<PlayerLevelSystem>();

        if (levelSystem == null)
        {
            Debug.LogError("[LevelHUD] PlayerLevelSystem not found!");
            return;
        }

        levelSystem.OnXPChanged.AddListener(UpdateXPBar);
        levelSystem.OnLevelUp.AddListener(ShowLevelUpPopup);

        if (xpBar != null)
        {
            xpBar.minValue = 0f;
            xpBar.maxValue = levelSystem.XPToNextLevel;
            xpBar.value = levelSystem.CurrentXP;
        }

        targetXPFill = levelSystem.CurrentXP;
        UpdateLevelText(levelSystem.CurrentLevel);

        if (levelUpPopup != null)
            levelUpPopup.SetActive(false);
    }

    private void OnDestroy()
    {
        if (levelSystem == null) return;
        levelSystem.OnXPChanged.RemoveListener(UpdateXPBar);
        levelSystem.OnLevelUp.RemoveListener(ShowLevelUpPopup);
    }

    private void Update()
    {
        if (xpBar != null && !Mathf.Approximately(xpBar.value, targetXPFill))
        {
            xpBar.value = Mathf.MoveTowards(
                xpBar.value,
                targetXPFill,
                barFillSpeed * xpBar.maxValue * Time.deltaTime
            );
        }
    }

    private void UpdateXPBar(float currentXP, float xpToNextLevel)
    {
        if (xpBar != null)
            xpBar.maxValue = xpToNextLevel;

        targetXPFill = currentXP;

        if (xpText != null)
            xpText.text = $"{Mathf.FloorToInt(currentXP)} / {Mathf.FloorToInt(xpToNextLevel)} XP";
    }

    private void ShowLevelUpPopup(int newLevel)
    {
        UpdateLevelText(newLevel);

        if (xpBar != null)
        {
            xpBar.maxValue = levelSystem.XPToNextLevel;
            xpBar.value = 0f;
        }
        targetXPFill = 0f;

        if (levelUpPopup != null)
            StartCoroutine(ShowPopupCoroutine(newLevel));
    }

    private void UpdateLevelText(int level)
    {
        if (levelText != null)
            levelText.text = $"LV. {level}";
    }

    private IEnumerator ShowPopupCoroutine(int newLevel)
    {
        if (levelUpPopup == null) yield break;

        if (levelUpText != null)
            levelUpText.text = $"LEVEL UP!\nLV. {newLevel}";

        levelUpPopup.SetActive(true);

        CanvasGroup cg = levelUpPopup.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < 0.4f)
            {
                elapsed += Time.deltaTime;
                cg.alpha = elapsed / 0.4f;
                yield return null;
            }
            cg.alpha = 1f;
        }

        yield return new WaitForSeconds(popupDuration);

        if (cg != null)
        {
            float elapsed = 0f;
            while (elapsed < 0.4f)
            {
                elapsed += Time.deltaTime;
                cg.alpha = 1f - (elapsed / 0.4f);
                yield return null;
            }
        }

        levelUpPopup.SetActive(false);
    }
}