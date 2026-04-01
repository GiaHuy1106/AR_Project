using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ArmorCategory
{
    public string categoryName;
    public List<GameObject> items;

    [HideInInspector]
    public int currentIndex = 0;
}

public class ArmorCustomizer : MonoBehaviour
{
    public List<ArmorCategory> armorCategories;

    // ===== NEXT =====
    public void Next(string categoryName)
    {
        //ArmorCategory
        ArmorCategory category = armorCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex++;
        if (category.currentIndex >= category.items.Count)
            category.currentIndex = 0; // loop lại

        UpdateCategory(category);
    }

    // ===== PREVIOUS =====
    public void Previous(string categoryName)
    {
        ArmorCategory category = armorCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex--;
        if (category.currentIndex < 0)
            category.currentIndex = category.items.Count - 1; // loop lại

        UpdateCategory(category);
    }

    public void RandomizeArmorParts(string categoryName)
    {
        ArmorCategory category = armorCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex = Random.Range(0, category.items.Count);
        UpdateCategory(category);

        Debug.Log("Randomized " + categoryName + " to index " + category.currentIndex);
    }

    public void Reset(string categoryName)
    {
        ArmorCategory category = armorCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex = 0;
        UpdateCategory(category);
        Debug.Log("Reset " + categoryName + " to index 0");
    }

    // ===== APPLY =====
    private void UpdateCategory(ArmorCategory category)
    {
        for (int i = 0; i < category.items.Count; i++)
        {
            category.items[i].SetActive(i == category.currentIndex);
        }
    }

    // ===== OPTIONAL: INIT =====
    private void Start()
    {
        foreach (var category in armorCategories)
        {
            UpdateCategory(category);
        }
    }
}