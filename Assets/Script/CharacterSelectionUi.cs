using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelectionUI : MonoBehaviour
{
    [Header("References")]
    public CharacterDatabase database;
    public CharacterManager characterManager;

    [Header("UI")]
    public Transform contentParent;
    public GameObject buttonPrefab;

    void Start()
    {
        GenerateCharacterButtons();
    }

    public void GenerateCharacterButtons()
    {
        // clear old buttons
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // create owned character buttons
        foreach (CharacterData character in database.characters)
        {
            if (!character.owned)
                continue;

            GameObject obj =
                Instantiate(buttonPrefab, contentParent);

            Image icon =
                obj.transform.Find("Icon")
                .GetComponent<Image>();

            TMP_Text text =
                obj.transform.Find("Name")
                .GetComponent<TMP_Text>();

            Button button =
                obj.GetComponent<Button>();

            // UI setup
            icon.sprite = character.icon;
            text.text = character.characterName;

            // switch character
            button.onClick.AddListener(() =>
            {
                characterManager.ChangeCharacter(character);
            });
        }
    }
}