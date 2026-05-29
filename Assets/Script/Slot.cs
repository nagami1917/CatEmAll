using UnityEngine;
using UnityEngine.EventSystems;

public class Slot : MonoBehaviour, IPointerClickHandler
{
    public GameObject currentItem;

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Slot clicked: " + eventData.button);

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            Debug.Log("RIGHT CLICK DETECTED");

            InventoryController inv = Object.FindFirstObjectByType<InventoryController>();

            if (inv != null)
            {
                inv.SplitItem(this);
            }
            else
            {
                Debug.LogError("InventoryController not found!");
            }
        }
    }
}