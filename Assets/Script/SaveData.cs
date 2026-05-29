using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;

    public string mapBoundary;

    public List<InventorySaveData> inventorySaveData;

    public List<HotBarSaveData> hotBarSaveData;

    // CHARACTER SYSTEM
    public List<bool> ownedCharacters;
        
    public string selectedCharacterID;
    public List<string> ownedCharacterIDs;

    public int playerLevel = 1;
    public float playerXP = 0f;

    public int playerCoins = 0;
}   