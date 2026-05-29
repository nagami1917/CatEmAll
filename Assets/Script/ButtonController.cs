using UnityEngine;

public class ButtonController : MonoBehaviour
{
    public GameObject inventoryPage;
    public GameObject teamPage;
    public GameObject gachaPage;

    void Start()
    {
        CloseAllPages();
    }

    public void OpenInventory()
    {
        CloseAllPages();
        inventoryPage.SetActive(true);
    }

    public void OpenTeam()
    {
        CloseAllPages();
        teamPage.SetActive(true);
    }

    public void OpenGacha()
    {
        CloseAllPages();
        gachaPage.SetActive(true);
    }

    void CloseAllPages()
    {
        inventoryPage.SetActive(false);
        teamPage.SetActive(false);
        gachaPage.SetActive(false);
    }
}