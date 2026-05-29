using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Cinemachine;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    private string saveLocation;

    private InventoryController inventoryController;
    private HotbarController hotBarController;
    private CharacterDatabase characterDatabase;
    private CharacterManager characterManager;
    private PlayerLevelSystem levelSystem;

    [Header("UI")]
    public CharacterSelectionUI selectionUI;

    private IEnumerator Start()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");

        inventoryController = Object.FindFirstObjectByType<InventoryController>();
        hotBarController = Object.FindFirstObjectByType<HotbarController>();
        selectionUI = Object.FindFirstObjectByType<CharacterSelectionUI>();
        levelSystem = Object.FindFirstObjectByType<PlayerLevelSystem>();

        yield return null;

        characterDatabase = Object.FindFirstObjectByType<CharacterDatabase>();
        characterManager = Object.FindFirstObjectByType<CharacterManager>();

        LoadGame();
    }

    public void SaveGame()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj == null)
        {
            Debug.LogError("No Player found with Player tag!");
            return;
        }

        CinemachineConfiner2D confiner =
            Object.FindFirstObjectByType<CinemachineConfiner2D>();

        string boundaryName = "";

        if (confiner != null && confiner.BoundingShape2D != null)
        {
            boundaryName = confiner.BoundingShape2D.gameObject.name;
        }

        List<string> ownedIDs = new List<string>();

        foreach (CharacterData character in characterDatabase.characters)
        {
            if (character.owned)
                ownedIDs.Add(character.characterID);
        }

        SaveData saveData = new SaveData
        {
            playerPosition = playerObj.transform.position,
            mapBoundary = boundaryName,
            inventorySaveData = inventoryController != null
                ? inventoryController.GetInventoryItems()
                : new List<InventorySaveData>(),
            hotBarSaveData = hotBarController != null
                ? hotBarController.GetHotbarItems()
                : new List<HotBarSaveData>(),
            ownedCharacterIDs = ownedIDs,
            selectedCharacterID = characterManager != null
                ? characterManager.GetSelectedCharacterID()
                : "",

            // Level / XP
            playerLevel = levelSystem != null ? levelSystem.CurrentLevel : 1,
            playerXP = levelSystem != null ? levelSystem.CurrentXP : 0f,

            // Coins
            playerCoins = CoinSystem.Instance != null ? CoinSystem.Instance.Coins : 0
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData, true));
        Debug.Log("Game Saved at: " + saveLocation);
    }

    public void LoadGame()
    {
        if (!File.Exists(saveLocation))
        {
            SaveGame();
            return;
        }

        SaveData saveData =
            JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

        // =========================
        // PLAYER LOAD
        // =========================
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            player.transform.position = saveData.playerPosition;

        // =========================
        // LEVEL / XP LOAD
        // =========================
        if (levelSystem != null)
            levelSystem.SetLevelAndXP(saveData.playerLevel, saveData.playerXP);

        // =========================
        // COINS LOAD
        // =========================
        if (CoinSystem.Instance != null)
            CoinSystem.Instance.AddCoins(saveData.playerCoins);

        // =========================
        // MAP LOAD
        // =========================
        var confiner = Object.FindFirstObjectByType<CinemachineConfiner2D>();
        var boundaryObj = GameObject.Find(saveData.mapBoundary);

        if (confiner != null && boundaryObj != null)
        {
            var collider = boundaryObj.GetComponent<PolygonCollider2D>();
            if (collider != null)
                confiner.BoundingShape2D = collider;
        }

        // =========================
        // INVENTORY LOAD
        // =========================
        if (inventoryController != null)
            inventoryController.SetInventoryItems(saveData.inventorySaveData);

        // =========================
        // HOTBAR LOAD
        // =========================
        if (hotBarController != null)
            hotBarController.SetHotbarItems(saveData.hotBarSaveData);

        // =========================
        // CHARACTER OWNERSHIP LOAD
        // =========================
        if (saveData.ownedCharacterIDs != null && characterDatabase != null)
        {
            foreach (CharacterData c in characterDatabase.characters)
            {
                c.owned = saveData.ownedCharacterIDs.Contains(c.characterID);
            }
        }

        // =========================
        // SELECTED CHARACTER LOAD
        // =========================
        if (!string.IsNullOrEmpty(saveData.selectedCharacterID) &&
            characterDatabase != null &&
            characterManager != null)
        {
            foreach (CharacterData c in characterDatabase.characters)
            {
                if (c.characterID == saveData.selectedCharacterID)
                {
                    characterManager.ChangeCharacter(c);
                    break;
                }
            }
        }

        // =========================
        // UI REFRESH
        // =========================
        StartCoroutine(RefreshCharacterUI());

        Debug.Log("Game Loaded");
    }

    private IEnumerator RefreshCharacterUI()
    {
        yield return null;

        if (selectionUI != null)
            selectionUI.GenerateCharacterButtons();
        else
            Debug.LogWarning("CharacterSelectionUI is NULL!");
    }
}