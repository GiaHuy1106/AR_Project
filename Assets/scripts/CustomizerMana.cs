using System.Collections.Generic;
using UnityEngine;

public class CustomizerMana : MonoBehaviour
{
    public GameObject Helmets;
    public ArmorCustomizer armorCustomizer;
    public FaceCustomizer faceCustomizer;

    public void hideHelmet()
    {
        if (Helmets == null) return;

        Helmets.SetActive(!Helmets.activeSelf); //bật/tắt trạng thái hiển thị của Helmets
    }

    public void save()
    {
        PlayerPrefs.Save(); // Lưu tất cả các thay đổi vào PlayerPrefs
    }

    public void reset()
    {
        if (armorCustomizer != null)
        {
            foreach (var category in armorCustomizer.armorCategories)
            {
                armorCustomizer.Reset(category.categoryName); // Reset từng category trong ArmorCustomizer
            }
        }

        if (faceCustomizer != null)
        {
            foreach (var category in faceCustomizer.faceCategories)
            {
                faceCustomizer.Reset(category.categoryName); // Reset từng category trong FaceCustomizer
            }
        }

        Debug.Log("Reset all categories to default.");
    }

    public void randomize()
    {
        if (armorCustomizer != null)
        {
            foreach (var category in armorCustomizer.armorCategories)
            {
                armorCustomizer.RandomizeArmorParts(category.categoryName);
            }
        }

        if (faceCustomizer != null)
        {
            foreach (var category in faceCustomizer.faceCategories)
            {
                faceCustomizer.RandomizeFaceParts(category.categoryName);
            }
        }

        Debug.Log("Randomized all categories.");
    }
}
