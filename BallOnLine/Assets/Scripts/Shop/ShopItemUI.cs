using DTT.UI.ProceduralUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [Header("Category & Data")]
    public ShopCategory itemCategory = ShopCategory.Ball; // Varsayýlan Ball, Trail objelerinde Trail seçilecek
    public ShopItemSO itemData;

    [Header("Shared Icons (Ortak Görseller)")]
    public Image imgBall;
    public Image imgLocked;

    [Header("5 State Buttons (Hiyerarþideki Butonlar)")]
    public GameObject btnUsing;        // Açýk Mavi (Kullanýmda)
    public GameObject btnUse;          // Koyu Mavi (Kullanýmda deðil)
    public GameObject btnLocked;       // Gri (Star isteyen)
    public GameObject btnCanBuy;       // Yeþil (Coin yeterli)
    public GameObject btnCanNotBuy;    // Kýrmýzý (Coin yetersiz)

    [Header("Texts (Fiyat ve Yýldýz Yazýlarý)")]
    public TextMeshProUGUI txtStarRequirement; // BtnLocked'ýn içindeki Text
    public TextMeshProUGUI txtCostCanBuy;      // BtnCanBuy'ýn içindeki Text
    public TextMeshProUGUI txtCostCannotBuy;   // BtnCanNotBuy'ýn içindeki Text

    public Gradient lightBlueGradient;
    public Gradient darkBlueGradient;
    public Gradient greenGradient;
    public Gradient redGradient;
    public Gradient grayGradient;

    private void Awake()
    {
        if (btnCanBuy != null)
        {
            Button btnGreen = btnCanBuy.GetComponent<Button>();
            if (btnGreen != null) btnGreen.onClick.AddListener(OnButtonClicked);
        }

        if (btnUse != null)
        {
            Button btnDarkBlue = btnUse.GetComponent<Button>();
            if (btnDarkBlue != null) btnDarkBlue.onClick.AddListener(OnButtonClicked);
        }

        gameObject.GetComponent<GradientEffect>().Batching = false; // GradientEffect'in otomatik olarak Batchlemeye çalýþmasýný engelle
    }

    public void Setup(ShopItemState state)
    {
        // 1. Ortak Verileri Doldur (Eðer shopImage boþsa mevcut beyaz top görselini bozma!)
        if (imgBall != null && itemData.shopImage != null)
        {
            imgBall.sprite = itemData.shopImage;
        }

        // Eðer bu bir Trail kutucuðuysa, üzerindeki önizleme TrailRenderer'ýna SO ayarlarýný otomatik uygula
        if (itemCategory == ShopCategory.Trail && imgBall != null)
        {
            TrailRenderer previewTrail = imgBall.GetComponent<TrailRenderer>();
            if (previewTrail != null)
            {
                itemData.ApplyToTrailRenderer(previewTrail);
            }
        }
        // Eger bu bir Line kutucuguysa, UI cizgi gorseline (imgBall alanina atanan ImgLine) materyal ve rengi uygula
        if (itemCategory == ShopCategory.Line && imgBall != null)
        {
            if (itemData.shopItemMaterial != null)
            {
                imgBall.material = itemData.shopItemMaterial;
            }

            // Ozel gradient veya hazir renkli sprite kullaniliyorsa beyaza cek, tek renkse o rengi uygula
            imgBall.color = itemData.useCustomGradient ? Color.white : itemData.shopItemColor;
        }

        if (txtStarRequirement != null) txtStarRequirement.text = itemData.requiredStars.ToString();
        if (txtCostCanBuy != null) txtCostCanBuy.text = itemData.coinCost.ToString();
        if (txtCostCannotBuy != null) txtCostCannotBuy.text = itemData.coinCost.ToString();

        if (btnLocked != null) btnLocked.SetActive(false);
        if (btnCanNotBuy != null) btnCanNotBuy.SetActive(false);
        if (btnCanBuy != null) btnCanBuy.SetActive(false);
        if (btnUsing != null) btnUsing.SetActive(false);
        if (btnUse != null) btnUse.SetActive(false);

        switch (state)
        {
            case ShopItemState.Locked_Gray:
                gameObject.GetComponent<GradientEffect>().Gradient = grayGradient;
                imgBall.gameObject.SetActive(false);
                imgLocked.gameObject.SetActive(true);
                if (btnLocked != null) btnLocked.SetActive(true);
                break;

            case ShopItemState.CannotBuy_Red:
                gameObject.GetComponent<GradientEffect>().Gradient = redGradient;
                imgBall.gameObject.SetActive(true);
                imgLocked.gameObject.SetActive(false);
                if (btnCanNotBuy != null) btnCanNotBuy.SetActive(true);
                break;

            case ShopItemState.CanBuy_Green:
                gameObject.GetComponent<GradientEffect>().Gradient = greenGradient;
                imgBall.gameObject.SetActive(true);
                imgLocked.gameObject.SetActive(false);
                if (btnCanBuy != null) btnCanBuy.SetActive(true);
                break;

            case ShopItemState.Equipped_LightBlue:
                gameObject.GetComponent<GradientEffect>().Gradient = lightBlueGradient;
                imgBall.gameObject.SetActive(true);
                imgLocked.gameObject.SetActive(false);
                if (btnUsing != null) btnUsing.SetActive(true);
                break;

            case ShopItemState.Owned_DarkBlue:
                gameObject.GetComponent<GradientEffect>().Gradient = darkBlueGradient;
                imgBall.gameObject.SetActive(true);
                imgLocked.gameObject.SetActive(false);
                if (btnUse != null) btnUse.SetActive(true);
                break;
        }
    }

    private void OnButtonClicked()
    {
        AudioManager.Instance.PlayAudioClip("Sound_ButtonClick");

        if (itemCategory == ShopCategory.Ball && BallShopManager.Instance != null)
        {
            BallShopManager.Instance.OnShopItemClicked(this);
        }
        else if (itemCategory == ShopCategory.Trail && TrailShopManager.Instance != null)
        {
            TrailShopManager.Instance.OnShopItemClicked(this);
        }
        else if (itemCategory == ShopCategory.Line && LineShopManager.Instance != null)
        {
            LineShopManager.Instance.OnShopItemClicked(this);
        }
    }
}

public enum ShopItemState
{
    Locked_Gray,
    CannotBuy_Red,
    CanBuy_Green,
    Equipped_LightBlue,
    Owned_DarkBlue
}
public enum ShopCategory
{
    Ball,
    Trail,
    Line
}
