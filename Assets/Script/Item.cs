using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;


public class Item : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int ID;
    public string Name;
    public int quantity = 1;
    public int maxStack = 9;



    private TMP_Text quantityText;
    public void Awake()
    {
        quantityText = GetComponentInChildren<TMP_Text>();
        UpdateQuantityDisplay();

    }
    public void UpdateQuantityDisplay()
    {
        if (quantityText != null)
            quantityText.text = quantity > 1 ? quantity.ToString() : "";


    }
    public int AddToStack(int amount)
    {
        int spaceLeft = maxStack - quantity;

        int amountToAdd = Mathf.Min(spaceLeft, amount);

        quantity += amountToAdd;

        UpdateQuantityDisplay();

        // return leftover
        return amount - amountToAdd;
    }
    public int RemoveFromStack(int amount)
    {
        int removedAmount = Mathf.Min(amount, quantity);
        quantity -= removedAmount;
        UpdateQuantityDisplay();
        return removedAmount;
    }
    public GameObject CloneItem(Transform parent)
    {
        GameObject clone = Instantiate(gameObject, parent);
        RectTransform rect = clone.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;

        Item cloneItem = clone.GetComponent<Item>();
        cloneItem.quantity = quantity;
        cloneItem.UpdateQuantityDisplay();

        return clone;
    }
    public virtual void UseItem()
    {
        Debug.Log($"Using item: {Name}");
    }

    public virtual void Pickup()
    {
        Sprite itemIcon = null;

        // 🔹 Try UI Image first
        Image uiImage = GetComponent<Image>();
        if (uiImage != null)
        {
            itemIcon = uiImage.sprite;
        }
        else
        {
            // 🔹 Fallback to SpriteRenderer (world item)
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                itemIcon = sr.sprite;
            }
        }

        if (ItemPickupUiController.Instance != null)
        {
            ItemPickupUiController.Instance.ShowItemPickup(Name, itemIcon);
        }
    }


}
