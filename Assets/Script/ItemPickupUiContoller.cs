using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPickupUiController : MonoBehaviour
{
    public static ItemPickupUiController Instance { get; private set; }
    public GameObject popupPrefab;
    public int maxPopups = 5;
    public float popupDuration = 3f;
    public float fadeOutDuration = 0.5f; // 🔥 Add this for consistent fade

    private readonly Queue<GameObject> activePopups = new();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogError("Multiple instances of ItemPickupUiController detected! Destroying duplicate.");
            Destroy(gameObject);
        }
    }

    public void ShowItemPickup(string itemName, Sprite itemIcon)
    {
        GameObject newPopup = Instantiate(popupPrefab, transform);

        // Set text
        TMP_Text textComponent = newPopup.GetComponentInChildren<TMP_Text>();
        if (textComponent != null)
        {
            textComponent.text = itemName;
        }
        else
        {
            Debug.LogError("TMP_Text component not found in popup prefab!");
        }

        // Set icon
        Image itemImage = newPopup.transform.Find("itemIcon")?.GetComponent<Image>();
        if (itemImage != null)
        {
            if (itemIcon == null)
            {
                Debug.LogWarning($"Item icon is NULL for item: {itemName}");
            }
            else
            {
                itemImage.sprite = itemIcon;
            }
        }
        else
        {
            Debug.LogError("ItemIcon GameObject not found in popup prefab!");
        }

        activePopups.Enqueue(newPopup);

        // Remove oldest popup if exceeding max
        if (activePopups.Count > maxPopups)
        {
            Destroy(activePopups.Dequeue());
        }

        StartCoroutine(FadeOutAndDestroy(newPopup));
    }

    private IEnumerator FadeOutAndDestroy(GameObject popup)
    {
        // Wait for popup duration
        yield return new WaitForSeconds(popupDuration);

        if (popup == null) yield break;

        // Get or add CanvasGroup
        CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = popup.AddComponent<CanvasGroup>();
        }

        // Fade out over fadeOutDuration seconds
        float elapsedTime = 0f;
        while (elapsedTime < fadeOutDuration)
        {
            if (popup == null) yield break;

            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeOutDuration);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        Destroy(popup);
    }
}