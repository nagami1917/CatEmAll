using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public CharacterData currentCharacter;

    private string selectedCharacterID;

    public void ChangeCharacter(CharacterData data)
    {
        currentCharacter = data;

        animator.runtimeAnimatorController = data.animatorController;

        selectedCharacterID = data.characterID;

        Debug.Log("Character changed to: " + data.characterName);
    }

    public string GetSelectedCharacterID()
    {
        return selectedCharacterID;
    }
}