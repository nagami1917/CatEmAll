using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    private ItemDictionary itemDictionary;

    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefabs;

    void Awake()
    {
        Debug.Log("InventoryController Awake called!");
    }

    void Start()
    {
        Debug.Log("InventoryController Start called!");
        itemDictionary = Object.FindFirstObjectByType<ItemDictionary>();

        if (inventoryPanel.transform.childCount == 0)
        {
            for (int i = 0; i < slotCount; i++)
            {
                Instantiate(slotPrefab, inventoryPanel.transform);
            }
        }
    }
   

    // =========================
    // ADD ITEM
    // =========================
    public bool AddItem(GameObject itemPrefab)
    {
        Item itemToAdd = itemPrefab.GetComponent<Item>();

        if (itemToAdd == null)
            return false;

        int remaining = itemToAdd.quantity;

        // =====================================
        // 1. STACK INTO EXISTING ITEMS
        // =====================================
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();

            if (slot == null || slot.currentItem == null)
                continue;

            Item slotItem = slot.currentItem.GetComponent<Item>();

            if (slotItem == null)
                continue;

            // Same item
            if (slotItem.ID == itemToAdd.ID)
            {
                // Only stack if not full
                if (slotItem.quantity < slotItem.maxStack)
                {
                    // 🔥 returns leftover amount
                    remaining = slotItem.AddToStack(remaining);

                    // fully added
                    if (remaining <= 0)
                        return true;
                }
            }
        }

        // =====================================
        // 2. PUT LEFTOVER INTO EMPTY SLOTS
        // =====================================
        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();

            if (slot == null || slot.currentItem != null)
                continue;

            // Create new item
            GameObject newItem =
                Instantiate(itemPrefab, slot.transform);

            newItem.GetComponent<RectTransform>()
                .anchoredPosition = Vector2.zero;

            Item newItemComp = newItem.GetComponent<Item>();

            if (newItemComp == null)
                continue;

            // 🔥 clamp to max stack
            int amount =
                Mathf.Min(newItemComp.maxStack, remaining);

            newItemComp.quantity = amount;

            newItemComp.UpdateQuantityDisplay();

            slot.currentItem = newItem;

            remaining -= amount;

            // fully added
            if (remaining <= 0)
                return true;
        }

        Debug.LogWarning("Inventory full!");

        return false;
    }

    // =========================
    // SAVE INVENTORY
    // =========================
    public List<InventorySaveData> GetInventoryItems()
    {
        List<InventorySaveData> invData =
            new List<InventorySaveData>();

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();

            if (slot == null)
                continue;

            if (slot.currentItem == null)
                continue;

            Item item = slot.currentItem.GetComponent<Item>();

            if (item == null)
                continue;

            invData.Add(new InventorySaveData
            {
                itemID = item.ID,
                slotIndex = slotTransform.GetSiblingIndex(),
                quantity = item.quantity
            });
        }

        return invData;
    }

    // =========================
    // LOAD INVENTORY
    // =========================
    public void SetInventoryItems(
        List<InventorySaveData> inventorySaveData)
    {
        // remove old slots
        foreach (Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject);
        }

        // create fresh slots
        for (int i = 0; i < slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform);
        }

        // load items
        foreach (InventorySaveData data in inventorySaveData)
        {
            if (data.slotIndex < 0 ||
                data.slotIndex >= slotCount)
                continue;

            Slot slot =
                inventoryPanel.transform
                .GetChild(data.slotIndex)
                .GetComponent<Slot>();

            GameObject itemPrefab =
                itemDictionary.GetItemPrefab(data.itemID);

            if (itemPrefab == null)
                continue;

            GameObject item =
                Instantiate(itemPrefab, slot.transform);

            item.GetComponent<RectTransform>()
                .anchoredPosition = Vector2.zero;

            Item itemComponent = item.GetComponent<Item>();

            if (itemComponent != null)
            {
                // 🔥 restore quantity
                itemComponent.quantity = data.quantity;

                itemComponent.UpdateQuantityDisplay();
            }

            slot.currentItem = item;
        }
    }

    // =========================
    // SPLIT STACK
    // =========================
    public bool SplitItem(Slot sourceSlot)
    {
        if (sourceSlot == null ||
            sourceSlot.currentItem == null)
            return false;

        Item sourceItem =
            sourceSlot.currentItem.GetComponent<Item>();

        // Can't split 1 item
        if (sourceItem == null ||
            sourceItem.quantity <= 1)
            return false;

        // Find empty slot
        Slot emptySlot = null;

        foreach (Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();

            if (slot != null && slot.currentItem == null)
            {
                emptySlot = slot;
                break;
            }
        }

        if (emptySlot == null)
        {
            Debug.Log("No empty slot for splitting!");
            return false;
        }

        // =====================================
        // SPLIT STACK
        // =====================================
        int splitAmount = sourceItem.quantity / 2;

        sourceItem.quantity -= splitAmount;

        sourceItem.UpdateQuantityDisplay();

        // clone item
        GameObject newItem =
            sourceItem.CloneItem(emptySlot.transform);

        Item newItemComponent =
            newItem.GetComponent<Item>();

        newItemComponent.quantity = splitAmount;

        newItemComponent.UpdateQuantityDisplay();

        emptySlot.currentItem = newItem;

        return true;
    }
}