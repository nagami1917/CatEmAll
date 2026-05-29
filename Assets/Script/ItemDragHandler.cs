using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Transform originalParent;
    Slot originalSlot;

    CanvasGroup canvasGroup;
    RectTransform rectTransform;

    [Header("Drop Settings")]
    public float minDropDistance = 2f;
    public float maxDropDistance = 2f;

    [SerializeField] private GameObject worldItemPrefab; // 🔥 assign in inspector

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalSlot = originalParent.GetComponent<Slot>();

        // 🔥 IMPORTANT: detach from slot so save system updates correctly
        if (originalSlot != null)
        {
            originalSlot.currentItem = null;
        }

        transform.SetParent(transform.root);

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.position = eventData.position;

        // Optional screen clamp
        rectTransform.position = new Vector3(
            Mathf.Clamp(rectTransform.position.x, 0, Screen.width),
            Mathf.Clamp(rectTransform.position.y, 0, Screen.height),
            0
        );
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        Slot targetSlot = null;

        if (eventData.pointerEnter != null)
        {
            targetSlot = eventData.pointerEnter.GetComponentInParent<Slot>();
        }

        // ✅ CASE 1: Dropped on slot
        if (targetSlot != null)
        {
            HandleSlotDrop(targetSlot);
            return;
        }

        // ✅ CASE 2: Dropped outside inventory → drop item
        if (!IsWithinInventory(eventData.position))
        {
            DropItem();
            return;
        }

        // ✅ CASE 3: Return to original slot
        ResetToOriginal();
    }

    void HandleSlotDrop(Slot targetSlot)
    {
        Slot sourceSlot = originalSlot;
        Item draggedItem = GetComponent<Item>();

        if (sourceSlot == null || draggedItem == null)
            return;

        // 🟢 EMPTY SLOT → MOVE
        if (targetSlot.currentItem == null)
        {
            transform.SetParent(targetSlot.transform);
            rectTransform.anchoredPosition = Vector2.zero;

            targetSlot.currentItem = gameObject;
            return;
        }

        Item targetItem = targetSlot.currentItem.GetComponent<Item>();

        // 🟡 SAME ITEM → STACK
        if (targetItem != null && targetItem.ID == draggedItem.ID)
        {
            int spaceLeft = targetItem.maxStack - targetItem.quantity;

            if (spaceLeft > 0)
            {
                int amount = Mathf.Min(spaceLeft, draggedItem.quantity);

                targetItem.AddToStack(amount);
                draggedItem.RemoveFromStack(amount);

                if (draggedItem.quantity <= 0)
                {
                    Destroy(gameObject);
                }
                else
                {
                    ResetToOriginal();
                }

                return;
            }
        }

        // 🔵 SWAP ITEMS
        GameObject temp = targetSlot.currentItem;

        // Move target → source
        temp.transform.SetParent(sourceSlot.transform);
        temp.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        sourceSlot.currentItem = temp;

        // Move dragged → target
        transform.SetParent(targetSlot.transform);
        rectTransform.anchoredPosition = Vector2.zero;
        targetSlot.currentItem = gameObject;
    }

    void ResetToOriginal()
    {
        transform.SetParent(originalParent);
        rectTransform.anchoredPosition = Vector2.zero;

        if (originalSlot != null)
        {
            originalSlot.currentItem = gameObject;
        }
    }

    bool IsWithinInventory(Vector2 mousePosition)
    {
        RectTransform inventoryRect = originalParent.parent.GetComponent<RectTransform>();
        return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, mousePosition);
    }

    void DropItem()
    {
        if (originalSlot != null)
        {
            originalSlot.currentItem = null;
        }

        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null) return;

        Vector2 offset = Random.insideUnitCircle.normalized * Random.Range(minDropDistance, maxDropDistance);
        Vector2 dropPos = (Vector2)player.position + offset;

        // 🔥 IMPORTANT: spawn WORLD item, not UI item
        if (worldItemPrefab != null)
        {
            Instantiate(worldItemPrefab, dropPos, Quaternion.identity);
        }
        else
        {
            Debug.LogError("World Item Prefab not assigned!");
        }

        Destroy(gameObject);
    }
}