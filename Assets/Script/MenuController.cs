using UnityEngine;

public class MenuController : MonoBehaviour
{
    [Header("Menu")]
    public GameObject menuCanvas;

    [Header("Tabs")]
    public GameObject playerTab;
    public GameObject inventoryTab;
    public GameObject settingTab;
    public GameObject gachaTab;

    [Header("Pages")]
    public GameObject characterList;
    public GameObject inventoryPage;
    public GameObject settingPage;
    public GameObject gachaPage;

    void Start()
    {
        menuCanvas.SetActive(false);

        CloseAll();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleMenu();
        }
    }

    public void ToggleMenu()
    {
        bool isOpen = !menuCanvas.activeSelf;

        menuCanvas.SetActive(isOpen);

        PauseController.SetPause(isOpen);

        if (!isOpen)
        {
            CloseAll();
        }
    }

    // =========================
    // OPEN SPECIFIC MENUS
    // =========================

    public void OpenInventory()
    {
        OpenMenu();

        CloseAll();

        inventoryTab.SetActive(true);
        inventoryPage.SetActive(true);
    }

    public void OpenPlayer()
    {
        OpenMenu();

        CloseAll();

        playerTab.SetActive(true);
        characterList.SetActive(true);
    }

    public void OpenSettings()
    {
        OpenMenu();

        CloseAll();

        settingTab.SetActive(true);
        settingPage.SetActive(true);
    }

    public void OpenGacha()
    {
        OpenMenu();

        CloseAll();

        gachaTab.SetActive(true);
        gachaPage.SetActive(true);
    }

    void OpenMenu()
    {
        menuCanvas.SetActive(true);

        PauseController.SetPause(true);
    }

    void CloseAll()
    {
        // Tabs
        playerTab.SetActive(false);
        inventoryTab.SetActive(false);
        settingTab.SetActive(false);
        gachaTab.SetActive(false);

        // Pages
        characterList.SetActive(false);
        inventoryPage.SetActive(false);
        settingPage.SetActive(false);
        gachaPage.SetActive(false);
    }
}