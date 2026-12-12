using DTT.UI.ProceduralUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [Header("Category & Data")]
    public ShopCategory itemCategory = ShopCategory.Ball;
    public ShopItemSO itemData;

    [Header("Shared Icons (Ortak Gorseller)")]
    public Image imgBall;
    public Image imgLocked;

    [Header("5 State Buttons (Hiyerarsideki Butonlar)")]
    public GameObject btnUsing;
    public GameObject btnUse;
    public GameObject btnLocked;
    public GameObject btnCanBuy;
    public GameObject btnCanNotBuy;

    [Header("Texts (Fiyat ve Yildiz Yazilari)")]
    public TextMeshProUGUI txtStarRequirement;
    public TextMeshProUGUI txtCostCanBuy;
    public TextMeshProUGUI txtCostCannotBuy;

    public Gradient lightBlueGradient;
    public Gradient darkBlueGradient;
    public Gradient greenGradient;
    public Gradient redGradient;
    public Gradient grayGradient;

    // Onbelleklenen bilesenler
    private GradientEffect gradientEffect;
    private TrailRenderer previewTrail;
    private SlideAnimation slideAnimation;
    private bool referencesCached;
    private bool staticDataInitialized;

    private bool hasState;
    private ShopItemState currentState;
    private bool needsGradientRefresh = true;

    private bool hasVisibilityState;
    private bool isVisibleInViewport = true;

    private void Awake()
    {
        EnsureReferences();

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
    }

    private void OnDisable()
    {
        // Sekme kapanip tekrar acildiginda GradientEffect renginin tazelenmesini garanti et
        needsGradientRefresh = true;
    }

    private void EnsureReferences()
    {
        if (referencesCached) return;
        referencesCached = true;

        gradientEffect = GetComponent<GradientEffect>();
        if (gradientEffect != null)
        {
            gradientEffect.Batching = false;
        }

        if (imgBall != null)
        {
            previewTrail = imgBall.GetComponent<TrailRenderer>();
            slideAnimation = imgBall.GetComponent<SlideAnimation>();
        }
    }

    private void InitializeStaticData()
    {
        if (staticDataInitialized || itemData == null) return;
        staticDataInitialized = true;

        if (imgBall != null && itemData.shopImage != null)
        {
            imgBall.sprite = itemData.shopImage;
        }

        if (itemCategory == ShopCategory.Trail && previewTrail != null)
        {
            itemData.ApplyToTrailRenderer(previewTrail);
        }

        if (itemCategory == ShopCategory.Line && imgBall != null)
        {
            if (itemData.shopItemMaterial != null)
            {
                imgBall.material = itemData.shopItemMaterial;
            }

            imgBall.color = itemData.useCustomGradient ? Color.white : itemData.shopItemColor;
        }

        if (txtStarRequirement != null) txtStarRequirement.text = itemData.requiredStars.ToString();
        if (txtCostCanBuy != null) txtCostCanBuy.text = itemData.coinCost.ToString();
        if (txtCostCannotBuy != null) txtCostCannotBuy.text = itemData.coinCost.ToString();
    }

    public void Setup(ShopItemState state)
    {
        EnsureReferences();
        InitializeStaticData();

        bool stateChanged = !hasState || currentState != state;

        if (stateChanged)
        {
            hasState = true;
            currentState = state;

            if (btnLocked != null) btnLocked.SetActive(false);
            if (btnCanNotBuy != null) btnCanNotBuy.SetActive(false);
            if (btnCanBuy != null) btnCanBuy.SetActive(false);
            if (btnUsing != null) btnUsing.SetActive(false);
            if (btnUse != null) btnUse.SetActive(false);

            switch (state)
            {
                case ShopItemState.Locked_Gray:
                    if (imgBall != null) imgBall.gameObject.SetActive(false);
                    if (imgLocked != null) imgLocked.gameObject.SetActive(true);
                    if (btnLocked != null) btnLocked.SetActive(true);
                    break;

                case ShopItemState.CannotBuy_Red:
                    if (imgBall != null) imgBall.gameObject.SetActive(true);
                    if (imgLocked != null) imgLocked.gameObject.SetActive(false);
                    if (btnCanNotBuy != null) btnCanNotBuy.SetActive(true);
                    break;

                case ShopItemState.CanBuy_Green:
                    if (imgBall != null) imgBall.gameObject.SetActive(true);
                    if (imgLocked != null) imgLocked.gameObject.SetActive(false);
                    if (btnCanBuy != null) btnCanBuy.SetActive(true);
                    break;

                case ShopItemState.Equipped_LightBlue:
                    if (imgBall != null) imgBall.gameObject.SetActive(true);
                    if (imgLocked != null) imgLocked.gameObject.SetActive(false);
                    if (btnUsing != null) btnUsing.SetActive(true);
                    break;

                case ShopItemState.Owned_DarkBlue:
                    if (imgBall != null) imgBall.gameObject.SetActive(true);
                    if (imgLocked != null) imgLocked.gameObject.SetActive(false);
                    if (btnUse != null) btnUse.SetActive(true);
                    break;
            }
        }

        // Obje aktifse gradient'i uygula, kapaliysa sekme acilinca uygulanmak uzere isaretle
        if (gameObject.activeInHierarchy)
        {
            if (stateChanged || needsGradientRefresh)
            {
                ApplyGradient(state);
                needsGradientRefresh = false;
            }
        }
        else
        {
            needsGradientRefresh = true;
        }
    }

    private void ApplyGradient(ShopItemState state)
    {
        if (gradientEffect == null) return;

        switch (state)
        {
            case ShopItemState.Locked_Gray:
                gradientEffect.Gradient = grayGradient;
                break;
            case ShopItemState.CannotBuy_Red:
                gradientEffect.Gradient = redGradient;
                break;
            case ShopItemState.CanBuy_Green:
                gradientEffect.Gradient = greenGradient;
                break;
            case ShopItemState.Equipped_LightBlue:
                gradientEffect.Gradient = lightBlueGradient;
                break;
            case ShopItemState.Owned_DarkBlue:
                gradientEffect.Gradient = darkBlueGradient;
                break;
        }
    }

    public void SetViewportVisible(bool visible, bool force = false)
    {
        EnsureReferences();

        if (!force && hasVisibilityState && isVisibleInViewport == visible) return;
        hasVisibilityState = true;
        isVisibleInViewport = visible;

        if (imgBall != null)
        {
            imgBall.enabled = visible;
        }

        if (slideAnimation != null)
        {
            slideAnimation.SetAnimationActive(visible);
        }

        if (previewTrail != null)
        {
            if (visible)
            {
                previewTrail.Clear();
                previewTrail.enabled = true;
                previewTrail.emitting = true;
            }
            else
            {
                previewTrail.emitting = false;
                previewTrail.Clear();
                previewTrail.enabled = false;
            }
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