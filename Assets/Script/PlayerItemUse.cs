using UnityEngine;

public class PlayerItemUse : MonoBehaviour
{
    private InventoryController inventoryController;

    void Start()
    {
        inventoryController = Object.FindFirstObjectByType<InventoryController>();
    }

    void Update()
    {
        // Press H to use first healing item found in inventory
        if (Input.GetKeyDown(KeyCode.H))
        {
            UseHealingItem();
        }
    }

    void UseHealingItem()
    {
        if (inventoryController == null) return;

        // Search inventory for healing item
        foreach (Transform slotTransform in inventoryController.inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>();
            if (slot == null || slot.currentItem == null) continue;

            HealingItem healingItem = slot.currentItem.GetComponent<HealingItem>();
            if (healingItem != null)
            {
                healingItem.UseItem();

                // Remove slot if quantity is 0
                if (healingItem.quantity <= 0)
                    slot.currentItem = null;

                return; // use one at a time
            }
        }

        Debug.Log("[PlayerItemUse] No healing item in inventory!");
    }
}