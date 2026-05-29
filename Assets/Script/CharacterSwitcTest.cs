using UnityEngine;

public class CharacterSwitchTester : MonoBehaviour
{
    public CharacterManager manager;

    public CharacterDatabase database;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            manager.ChangeCharacter(database.characters[0]);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            manager.ChangeCharacter(database.characters[1]);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            manager.ChangeCharacter(database.characters[2]);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            manager.ChangeCharacter(database.characters[3]);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            manager.ChangeCharacter(database.characters[4]);
        }   

    }
}