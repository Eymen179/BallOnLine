using System.Collections.Generic;
using UnityEngine;

public class LineShopManager : MonoBehaviour
{
    public static LineShopManager Instance;

    [Header("Line Shop References")]
    public List<ShopItemUI> allLineItems;

    private string currentEquippedLineID;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        // Varsayilan olarak "Line1" secili gelir
        currentEquippedLineID = PlayerPrefs.GetString("EquippedLineSkin", "Line1");
        RefreshShopUI();
        ShopHierarchySorter.SortItemsByOwnership(allLineItems, currentEquippedLineID, "Line1");
    }

    public void RefreshShopUI()
    {
        int totalStars = StarManager.Instance != null ? StarManager.Instance.totalStars : 0;
        int totalCoins = CoinManager.Instance != null ? CoinManager.Instance.coinAmount : 0;

        foreach (var itemUI in allLineItems)
        {
            if (itemUI == null || itemUI.itemData == null) continue;

            ShopItemSO data = itemUI.itemData;
            bool isOwned = PlayerPrefs.GetInt("SkinOwned_" + data.itemID, 0) == 1;

            // Ilk cizgi skini her zaman acik ve ucretsizdir
            if (data.itemID == "Line1") isOwned = true;

            if (isOwned)
            {
                if (currentEquippedLineID == data.itemID) itemUI.Setup(ShopItemState.Equipped_LightBlue);
                else itemUI.Setup(ShopItemState.Owned_DarkBlue);
            }
            else
            {
                if (totalStars < data.requiredStars) itemUI.Setup(ShopItemState.Locked_Gray);
                else if (totalCoins >= data.coinCost) itemUI.Setup(ShopItemState.CanBuy_Green);
                else itemUI.Setup(ShopItemState.CannotBuy_Red);
            }
        }
    }

    public void OnShopItemClicked(ShopItemUI clickedItem)
    {
        ShopItemSO data = clickedItem.itemData;
        bool isOwned = PlayerPrefs.GetInt("SkinOwned_" + data.itemID, 0) == 1;
        if (data.itemID == "Line1") isOwned = true;

        if (isOwned)
        {
            EquipLine(data);
        }
        else
        {
            int totalCoins = CoinManager.Instance.coinAmount;
            if (totalCoins >= data.coinCost)
            {
                CoinManager.Instance.UpdateCoinAmount(-data.coinCost);
                PlayerPrefs.SetInt("SkinOwned_" + data.itemID, 1);
                EquipLine(data);

                if (ShopMenuManager.Instance != null && ShopMenuManager.Instance.txtTotalCoins != null)
                {
                    ShopMenuManager.Instance.txtTotalCoins.text = CoinManager.Instance.coinAmount.ToString();
                }

                // Coin azaldigi icin diger sekmelerdeki satin alma durumlarini da yenile
                if (BallShopManager.Instance != null) BallShopManager.Instance.RefreshShopUI();
                if (TrailShopManager.Instance != null) TrailShopManager.Instance.RefreshShopUI();
            }
        }
    }

    private void EquipLine(ShopItemSO data)
    {
        currentEquippedLineID = data.itemID;
        PlayerPrefs.SetString("EquippedLineSkin", data.itemID);
        PlayerPrefs.Save();

        RefreshShopUI();
    }
}