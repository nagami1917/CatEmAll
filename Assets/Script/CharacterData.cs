    using UnityEngine;

    [System.Serializable]
    public class CharacterData
    {
        public string characterID;
        public string characterName;

        public Sprite icon;
    
        public RuntimeAnimatorController animatorController;

        public int rarity;

        public bool owned;
    }