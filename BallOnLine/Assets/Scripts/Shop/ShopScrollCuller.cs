using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ShopScrollCuller : MonoBehaviour
{
    [Header("Culling Ayarlari")]
    [Tooltip("Viewport yuksekligine gore tolerans orani. 0 = tam kenar, -0.05 = biraz daha erken kapatir.")]
    [Range(-0.2f, 0.2f)]
    public float viewportPaddingRatio = 0f;

    private ScrollRect scrollRect;
    private RectTransform viewportRect;
    private ShopItemUI[] shopItems;
    private RectTransform[] itemRects;

    // Her scroll hareketinde yeni dizi olusturmamak icin onceden ayrilmis diziler
    private readonly Vector3[] viewportCorners = new Vector3[4];
    private readonly Vector3[] itemCorners = new Vector3[4];

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        viewportRect = scrollRect.viewport != null
            ? scrollRect.viewport
            : scrollRect.GetComponent<RectTransform>();

        CacheItems();
    }

    private void OnEnable()
    {
        if (scrollRect != null)
        {
            scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
        }

        RefreshVisibility(true);
        StartCoroutine(RefreshAfterLayout());
    }

    private void OnDisable()
    {
        if (scrollRect != null)
        {
            scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
        }
    }

    public void CacheItems()
    {
        if (scrollRect == null || scrollRect.content == null) return;

        shopItems = scrollRect.content.GetComponentsInChildren<ShopItemUI>(true);
        itemRects = new RectTransform[shopItems.Length];

        for (int i = 0; i < shopItems.Length; i++)
        {
            itemRects[i] = shopItems[i].GetComponent<RectTransform>();
        }
    }

    private IEnumerator RefreshAfterLayout()
    {
        yield return null;
        RefreshVisibility(true);
    }

    private void OnScrollValueChanged(Vector2 scrollPos)
    {
        RefreshVisibility(false);
    }

    // Ileride SetSiblingIndex ile siralama yapildiginda bu metot tekrar cagrilabilir
    public void RefreshVisibility(bool force = false)
    {
        if (viewportRect == null || shopItems == null) return;

        viewportRect.GetWorldCorners(viewportCorners);
        float viewportHeight = viewportCorners[1].y - viewportCorners[0].y;
        float padding = viewportHeight * viewportPaddingRatio;

        float viewMinY = viewportCorners[0].y - padding;
        float viewMaxY = viewportCorners[1].y + padding;

        for (int i = 0; i < shopItems.Length; i++)
        {
            if (shopItems[i] == null || itemRects[i] == null) continue;

            itemRects[i].GetWorldCorners(itemCorners);
            float itemMinY = itemCorners[0].y;
            float itemMaxY = itemCorners[1].y;

            bool isVisible = (itemMaxY >= viewMinY) && (itemMinY <= viewMaxY);
            shopItems[i].SetViewportVisible(isVisible, force);
        }
    }
}