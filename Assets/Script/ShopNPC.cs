using UnityEngine;
using TMPro;

public class ShopNPC : MonoBehaviour
{
    [Header("Interact Settings")]
    public float interactRange = 5f;

    [Header("Interact Prompt")]
    public GameObject interactPrompt;
    public TMP_Text interactText;

    [Header("References")]
    public NPCDialogue npcDialogue;

    private Transform player;
    private bool playerInRange = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        Debug.Log("Player found: " + (player != null));

        if (interactPrompt != null)
            interactPrompt.SetActive(false);

        if (interactText != null)
            interactText.text = "Press E to Talk";
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);

        // Entered range
        if (dist <= interactRange && !playerInRange)
        {
            playerInRange = true;
            Debug.Log("Player entered range!");
            if (interactPrompt != null)
                interactPrompt.SetActive(true);
            else
                Debug.LogWarning("InteractPrompt is NULL!");
        }

        // Left range
        if (dist > interactRange && playerInRange)
        {
            playerInRange = false;
            Debug.Log("Player left range!");
            if (interactPrompt != null)
                interactPrompt.SetActive(false);

            if (npcDialogue != null)
                npcDialogue.ForceClose();
        }

        // Press E
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E pressed! DialogueActive: " + npcDialogue?.IsDialogueActive());
            if (npcDialogue != null && !npcDialogue.IsDialogueActive())
            {
                if (interactPrompt != null)
                    interactPrompt.SetActive(false);

                npcDialogue.StartOpeningDialogue();
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}