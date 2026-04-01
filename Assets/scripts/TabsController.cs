using UnityEngine;
using UnityEngine.UI;

public class TabsController : MonoBehaviour
{
    public GameObject[] tabs;
    public GameObject[] tabContents;
    private Color selectedColor = Color.white;
    private Color unselectedColor = Color.gray;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (tabs.Length > 0)
        {
            SelectTab(0);
        }
    }

    public void SelectTab(int selectedIndex)
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            bool isSelected = i == selectedIndex;

            if (i < tabContents.Length && tabContents[i] != null)
            {
                tabContents[i].SetActive(isSelected);
            }

            if (tabs[i] == null)
            {
                continue;
            }

            Image tabImage = tabs[i].GetComponent<Image>();
            if (tabImage != null)
            {
                tabImage.color = isSelected ? selectedColor : unselectedColor;
            }
        }
    }
}
