using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopUI : MonoBehaviour
{
    [Header("Shop Panel")]
    public GameObject shopPanel;

    [Header("Coin Display")]
    public TMP_Text coinText;

    [Header("Item For Sale")]
    public GameObject healingItemPrefab;
    public int healingItemCost = 20;
    public TMP_Text healingItemCostText;
    public Button buyHealingItemButton;
    public Button closeShopButton;

    [Header("Drag Settings")]
    public RectTransform draggablePanel;

    private InventoryController inventoryController;
    private CoinSystem coinSystem;
    private NPCDialogue npcDialogue;
    private bool isDragging = false;
    private Vector2 dragOffset;

    void Start()
    {
        inventoryController = Object.FindFirstObjectByType<InventoryController>();
        coinSystem = Object.FindFirstObjectByType<CoinSystem>();
        npcDialogue = Object.FindFirstObjectByType<NPCDialogue>();

        if (healingItemCostText != null)
            healingItemCostText.text = healingItemCost + " coins";

        if (buyHealingItemButton != null)
            buyHealingItemButton.onClick.AddListener(BuyHealingItem);

        if (closeShopButton != null)
            closeShopButton.onClick.AddListener(CloseShop);

        if (coinSystem != null)
            coinSystem.OnCoinsChanged.AddListener(UpdateCoinDisplay);

        if (shopPanel != null)
            shopPanel.SetActive(false);

        UpdateCoinDisplay(coinSystem != null ? coinSystem.Coins : 0);
    }

    public void ToggleShop()
    {
        if (shopPanel == null) return;
        shopPanel.SetActive(!shopPanel.activeSelf);
        UpdateCoinDisplay(coinSystem != null ? coinSystem.Coins : 0);
    }

    public void CloseShop()
    {
        if (shopPanel != null)
            shopPanel.SetActive(false);

        // Only trigger closing dialogue if shop was actually open
        if (npcDialogue != null && shopPanel != null && shopPanel.activeSelf == false)
            return;

        if (npcDialogue != null)
            npcDialogue.StartClosingDialogue();
    }

    public void BuyHealingItem()
    {
        if (coinSystem == null || inventoryController == null) return;

        if (coinSystem.SpendCoins(healingItemCost))
        {
            bool added = inventoryController.AddItem(healingItemPrefab);
            if (!added)
            {
                coinSystem.AddCoins(healingItemCost);
                Debug.Log("[Shop] Inventory full! Refunded.");
            }
            else
            {
                Debug.Log("[Shop] Bought Healing Item!");
                UpdateCoinDisplay(coinSystem.Coins);
            }
        }
        else
        {
            Debug.Log("[Shop] Not enough coins!");
        }
    }

    void UpdateCoinDisplay(int amount)
    {
        if (coinText != null)
            coinText.text = "Coins: " + amount;
    }

    public void OnBeginDrag()
    {
        isDragging = true;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            draggablePanel,
            Input.mousePosition,
            null,
            out dragOffset
        );
    }

    public void OnDrag()
    {
        if (!isDragging) return;
        Vector2 mousePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            draggablePanel.parent as RectTransform,
            Input.mousePosition,
            null,
            out mousePos
        );
        draggablePanel.localPosition = mousePos - dragOffset;
    }

    public void OnEndDrag()
    {
        isDragging = false;
    }
}