using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{
    public GameObject hotbarPanel;
    public GameObject slotPrefab;
    public int slotCount = 10;

    private ItemDictionary itemDictionary;
    private Key[] hotbarKeys;

    private void Awake()
    {
        itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();

        hotbarKeys = new Key[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            hotbarKeys[i] = i < 9
                ? (Key)((int)Key.Digit1 + i)
                : Key.Digit0;
        }
    }

    void Update()
    {
        for (int i = 0; i < slotCount; i++)
        {
            if (Keyboard.current != null &&
                Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
            {
                UseItemInSlot(i);
            }
        }
    }

    void UseItemInSlot(int slotIndex)
    {
        if (hotbarPanel == null) return;
        if (slotIndex < 0 || slotIndex >= hotbarPanel.transform.childCount) return;

        Slot slot = hotbarPanel.transform.GetChild(slotIndex).GetComponent<Slot>();

        if (slot != null && slot.currentItem != null)
        {
            Item item = slot.currentItem.GetComponent<Item>();

            if (item != null)
            {
                item.UseItem();
            }
        }
    }

    // =========================
    // SAVE HOTBAR (FIXED TYPE)
    // =========================
    public List<HotBarSaveData> GetHotbarItems()
    {
        List<HotBarSaveData> hotbarData = new List<HotBarSaveData>();

        foreach (Transform slotTransform in hotbarPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();

            if (slot == null || slot.currentItem == null)
                continue;

            Item item = slot.currentItem.GetComponent<Item>();

            if (item == null)
                continue;

            hotbarData.Add(new HotBarSaveData
            {
                itemID = item.ID,
                slotIndex = slotTransform.GetSiblingIndex(),
                quantity = item.quantity
            });
        }

        return hotbarData;
    }

    // =========================
    // LOAD HOTBAR (FIXED TYPE)
    // =========================
    public void SetHotbarItems(List<HotBarSaveData> hotbarSaveData)
    {
        if (hotbarPanel == null || slotPrefab == null)
        {
            Debug.LogError("HotbarPanel or SlotPrefab is not assigned!");
            return;
        }

        if (hotbarSaveData == null)
        {
            Debug.LogWarning("HotbarSaveData is NULL!");
            return;
        }

        // Clear old slots
        for (int i = hotbarPanel.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(hotbarPanel.transform.GetChild(i).gameObject);
        }

        // Create fresh slots
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, hotbarPanel.transform);
        }

        // Load saved items
        foreach (HotBarSaveData data in hotbarSaveData)
        {
            if (data.slotIndex < 0 || data.slotIndex >= slotCount)
                continue;

            Slot slot = hotbarPanel.transform
                .GetChild(data.slotIndex)
                .GetComponent<Slot>();

            if (slot == null || itemDictionary == null)
                continue;

            GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID);

            if (itemPrefab == null)
                continue;

            GameObject item = Instantiate(itemPrefab, slot.transform);
            item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;

            Item itemComponent = item.GetComponent<Item>();

            if (itemComponent != null)
            {
                itemComponent.quantity = data.quantity;
                itemComponent.UpdateQuantityDisplay();
            }

            slot.currentItem = item;
        }
    }
}