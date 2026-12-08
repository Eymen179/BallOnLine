using UnityEngine;

public class SkinManager : MonoBehaviour
{
    public static SkinManager Instance;

    [Header("All Ball Skins")]
    public ShopItemSO[] allBallSkins;

    [Header("All Trail Skins")]
    public ShopItemSO[] allTrailSkins;

    [Header("All Line Skins")]
    public ShopItemSO[] allLineSkins;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public ShopItemSO GetEquippedBallSkin()
    {
        string equippedID = PlayerPrefs.GetString("EquippedBallSkin", "Ball1");

        foreach (var skin in allBallSkins)
        {
            if (skin.itemID == equippedID) return skin;
        }

        if (allBallSkins.Length > 0) return allBallSkins[0];
        return null;
    }

    public ShopItemSO GetEquippedTrailSkin()
    {
        string equippedID = PlayerPrefs.GetString("EquippedTrailSkin", "Trail1");

        foreach (var trail in allTrailSkins)
        {
            if (trail.itemID == equippedID) return trail;
        }

        if (allTrailSkins.Length > 0) return allTrailSkins[0];
        return null;
    }

    public ShopItemSO GetEquippedLineSkin()
    {
        string equippedID = PlayerPrefs.GetString("EquippedLineSkin", "Line1");

        foreach (var line in allLineSkins)
        {
            if (line.itemID == equippedID) return line;
        }

        if (allLineSkins.Length > 0) return allLineSkins[0];
        return null;
    }
}