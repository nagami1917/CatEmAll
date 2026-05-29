using UnityEngine;
using TMPro;
using System.Collections;

public class NPCDialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text npcNameText;
    public TMP_Text dialogueText;
    public GameObject nextButton;

    [Header("NPC Name")]
    public string npcName = "Jaket";

    [Header("Opening Lines")]
    [TextArea(2, 4)]
    public string[] openingLines = {
        "Hello welcome at Jaketshop!"
    };

    [Header("Closing Lines")]
    [TextArea(2, 4)]
    public string[] closingLines = {
        "Thank you for buying, come again!!"
    };

    [Header("Typing Effect")]
    public float typingSpeed = 0.05f;

    private int currentLine = 0;
    private bool isTyping = false;
    private bool isClosingDialogue = false;
    private ShopUI shopUI;

    // ── Track dialogueActive with stack trace ──────────────────
    private bool _dialogueActive = false;
    private bool dialogueActive
    {
        get => _dialogueActive;
        set
        {
            Debug.Log("dialogueActive set to: " + value + "\n" + System.Environment.StackTrace);
            _dialogueActive = value;
        }
    }

    void Start()
    {
        shopUI = Object.FindFirstObjectByType<ShopUI>();

        dialogueActive = false;
        isTyping = false;
        currentLine = 0;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (nextButton != null)
            nextButton.SetActive(false);
    }

    public void StartOpeningDialogue()
    {
        Debug.Log("StartOpeningDialogue called! active=" + dialogueActive);
        if (dialogueActive) return;

        isClosingDialogue = false;
        currentLine = 0;
        dialogueActive = true;

        if (npcNameText != null)
            npcNameText.text = npcName;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowLine(openingLines[currentLine]);
    }

    public void StartClosingDialogue()
    {
        Debug.Log("StartClosingDialogue called! active=" + dialogueActive);
        if (dialogueActive) return;

        isClosingDialogue = true;
        currentLine = 0;
        dialogueActive = true;

        if (npcNameText != null)
            npcNameText.text = npcName;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowLine(closingLines[currentLine]);
    }

    public void OnNextButtonClicked()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            isTyping = false;
            dialogueText.text = isClosingDialogue
                ? closingLines[currentLine]
                : openingLines[currentLine];

            if (nextButton != null)
                nextButton.SetActive(true);
            return;
        }

        currentLine++;

        string[] lines = isClosingDialogue ? closingLines : openingLines;

        if (currentLine >= lines.Length)
        {
            if (isClosingDialogue)
            {
                EndDialogue();
            }
            else
            {
                EndDialogue();
                if (shopUI != null)
                    shopUI.ToggleShop();
            }
            return;
        }

        ShowLine(lines[currentLine]);
    }

    void ShowLine(string line)
    {
        if (nextButton != null)
            nextButton.SetActive(false);

        StartCoroutine(TypeLine(line));
    }

    IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;

        if (nextButton != null)
            nextButton.SetActive(true);
    }

    void EndDialogue()
    {
        dialogueActive = false;
        isTyping = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (nextButton != null)
            nextButton.SetActive(false);
    }

    public void ForceClose()
    {
        StopAllCoroutines();
        isTyping = false;
        dialogueActive = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (nextButton != null)
            nextButton.SetActive(false);
    }

    public bool IsDialogueActive() => _dialogueActive;
}