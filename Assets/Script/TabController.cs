using UnityEngine;

public class TabController : MonoBehaviour
{
    public GameObject[] pages;

    void Start()
    {
        OpenTab(0); // default open page
    }

    public void OpenTab(int index)
    {
        // Hide all pages
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false);
        }

        // Open selected page
        pages[index].SetActive(true);
    }
}