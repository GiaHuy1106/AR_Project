using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

[System.Serializable]
public class FaceCategory
{
    public string categoryName;
    public List<GameObject> items;

    [HideInInspector]
    public int currentIndex = 0;
}

public class FaceCustomizer : MonoBehaviour
{
    public List<FaceCategory> faceCategories;

    // ===== NEXT =====
    public void Next(string categoryName)
    {
        //ArmorCategory
        FaceCategory category = faceCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex++;
        if (category.currentIndex >= category.items.Count)
            category.currentIndex = 0; // loop lại

        UpdateCategory(category);
    }

    // ===== PREVIOUS =====
    public void Previous(string categoryName)
    {
        FaceCategory category = faceCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex--;
        if (category.currentIndex < 0)
            category.currentIndex = category.items.Count - 1; // loop lại

        UpdateCategory(category);
    }

    public void RandomizeFaceParts(string categoryName)
    {
        FaceCategory category = faceCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex = Random.Range(0, category.items.Count);
        UpdateCategory(category);

        Debug.Log("Randomized " + categoryName + " to index " + category.currentIndex);
    }

    public void Reset(string categoryName)
    {
        FaceCategory category = faceCategories.Find(c => c.categoryName == categoryName);
        if (category == null || category.items.Count == 0) return;

        category.currentIndex = 0;
        UpdateCategory(category);
        Debug.Log("Reset " + categoryName + " to index 0");
    }

    // ===== APPLY =====
    private void UpdateCategory(FaceCategory category)
    {
        for (int i = 0; i < category.items.Count; i++)
        {
            category.items[i].SetActive(i == category.currentIndex);
        }
    }

    // ===== OPTIONAL: INIT =====
    private void Start()
    {
        foreach (var category in faceCategories)
        {
            UpdateCategory(category);
        }
    }
}
