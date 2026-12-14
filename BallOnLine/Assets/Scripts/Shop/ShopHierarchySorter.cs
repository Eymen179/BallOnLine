using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class ShopHierarchySorter
{
    public static void SortItemsByOwnership(List<ShopItemUI> items, string equippedID, string defaultFreeID)
    {
        if (items == null || items.Count == 0) return;

        int siblingIndex = 0;

        // 1. En ust sira: Su an kullanilan (Using) skin
        for (int i = 0; i < items.Count; i++)
        {
            ShopItemUI item = items[i];
            if (item == null || item.itemData == null) continue;

            if (item.itemData.itemID == equippedID)
            {
                item.transform.SetSiblingIndex(siblingIndex++);
            }
        }

        // 2. Orta sira: Sahip olunan ama kullanilmayan (Use) skinler (1..n sirasi korunur)
        for (int i = 0; i < items.Count; i++)
        {
            ShopItemUI item = items[i];
            if (item == null || item.itemData == null) continue;

            string id = item.itemData.itemID;
            if (id == equippedID) continue;

            bool isOwned = (id == defaultFreeID) || (PlayerPrefs.GetInt("SkinOwned_" + id, 0) == 1);
            if (isOwned)
            {
                item.transform.SetSiblingIndex(siblingIndex++);
            }
        }

        // 3. Alt sira: Henuz satin alinmamis skinler (1..n sirasi korunur)
        for (int i = 0; i < items.Count; i++)
        {
            ShopItemUI item = items[i];
            if (item == null || item.itemData == null) continue;

            string id = item.itemData.itemID;
            if (id == equippedID) continue;

            bool isOwned = (id == defaultFreeID) || (PlayerPrefs.GetInt("SkinOwned_" + id, 0) == 1);
            if (!isOwned)
            {
                item.transform.SetSiblingIndex(siblingIndex++);
            }
        }

        // Aktif olan sekmede (ornegin sahne acildiginda acik gelen BallShop) layout ve culling'i aninda yenile
        RefreshLayoutAndCuller(items);
    }

    private static void RefreshLayoutAndCuller(List<ShopItemUI> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == null) continue;

            RectTransform contentRect = items[i].transform.parent as RectTransform;
            if (contentRect != null && contentRect.gameObject.activeInHierarchy)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);

                ShopScrollCuller culler = contentRect.GetComponentInParent<ShopScrollCuller>();
                if (culler != null)
                {
                    culler.RefreshVisibility(true);
                }
            }
            break;
        }
    }
}