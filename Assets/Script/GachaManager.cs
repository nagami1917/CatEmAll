using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class GachaManager : MonoBehaviour
{
    [Header("Database")]
    public CharacterDatabase database;

    [Header("Character Selection")]
    public CharacterSelectionUI selectionUI;

    [Header("Result UI")]
    public GameObject resultUI;

    public Animator cardAnimator;

    [Header("UI")]
    public Image glowImage;

    public Image characterIcon;

    public TMP_Text characterName;

    [Header("Adaptive Gacha")]
    public int badLuckStreak = 0;

    public void PullCharacter()
    {
        StartCoroutine(PullRoutine());
    }

    IEnumerator PullRoutine()
    {
        List<CharacterData> availableCharacters =
            new List<CharacterData>();

        // GET ONLY UNOWNED CHARACTERS
        foreach (CharacterData character in database.characters)
        {
            if (!character.owned)
            {
                availableCharacters.Add(character);
            }
        }

        // ALL OWNED
        if (availableCharacters.Count == 0)
        {
            resultUI.SetActive(true);

            characterName.text =
                "All Characters Owned!";

            yield break;
        }

        // WEIGHTED RARITY
        int rarityRoll = GetWeightedRarity();

        // FILTER BY RARITY
        List<CharacterData> rarityPool =
            new List<CharacterData>();

        foreach (CharacterData character in availableCharacters)
        {
            if (character.rarity == rarityRoll)
            {
                rarityPool.Add(character);
            }
        }

        // FALLBACK
        if (rarityPool.Count == 0)
        {
            rarityPool = availableCharacters;
        }

        // RANDOM CHARACTER
        int randomIndex =
            Random.Range(0, rarityPool.Count);

        CharacterData pulledCharacter =
            rarityPool[randomIndex];

        // UNLOCK CHARACTER
        pulledCharacter.owned = true;

        // REFRESH COLLECTION UI
        selectionUI.GenerateCharacterButtons();

        // SHOW RESULT UI
        resultUI.SetActive(true);

        // WAIT 1 FRAME
        yield return null;

        // HIDE ICON FIRST
        characterIcon.gameObject.SetActive(false);

        // HIDE GLOW FIRST
        glowImage.gameObject.SetActive(false);

        // CLEAR NAME
        characterName.text = "";

        // PLAY CARD ANIMATION
        cardAnimator.Play("CardReveal");

        // WAIT FOR REVEAL
        yield return new WaitForSeconds(1.5f);

        // SHOW ICON
        characterIcon.gameObject.SetActive(true);

        // SHOW GLOW
        glowImage.gameObject.SetActive(true);

        // SET CHARACTER IMAGE
        characterIcon.sprite =
            pulledCharacter.icon;

        // SET NAME
        characterName.text =
            pulledCharacter.characterName;

        // SET GLOW COLOR
        SetGlowColor(pulledCharacter.rarity);

        // PITY SYSTEM
        if (pulledCharacter.rarity >= 3)
        {
            badLuckStreak = 0;
        }
        else
        {
            badLuckStreak++;
        }

        Debug.Log(
            "Pulled: " +
            pulledCharacter.characterName
        );
    }

    int GetWeightedRarity()
    {
        int commonChance = 80;
        int rareChance = 15;
        int epicChance = 4;
        int legendaryChance = 1;

        // PITY BOOST
        if (badLuckStreak >= 5)
        {
            epicChance += 1;
            legendaryChance += 1;

            commonChance -= 2;
            rareChance -= 2;
        }

        int roll = Random.Range(1, 101);

        // LEGENDARY
        if (roll <= legendaryChance)
            return 4;

        roll -= legendaryChance;

        // EPIC
        if (roll <= epicChance)
            return 3;

        roll -= epicChance;

        // RARE
        if (roll <= rareChance)
            return 2;

        // COMMON
        return 1;
    }

    void SetGlowColor(int rarity)
    {
        switch (rarity)
        {
            // COMMON
            case 1:
                glowImage.color =
                    new Color(0f, 1f, 0f, 0.5f);
                break;

            // RARE
            case 2:
                glowImage.color =
                    new Color(0f, 0.5f, 1f, 0.6f);
                break;

            // EPIC
            case 3:
                glowImage.color =
                    new Color(0.7f, 0f, 1f, 0.7f);
                break;

            // LEGENDARY
            case 4:
                glowImage.color =
                    new Color(1f, 0.8f, 0f, 0.85f);
                break;
        }
    }

    public void CloseResultUI()
    {
        resultUI.SetActive(false);
    }
}