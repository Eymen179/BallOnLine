using UnityEngine;
using DG.Tweening;

public class SlideAnimation : MonoBehaviour
{
    [Header("Animasyon Ayarlari")]
    [Tooltip("Ikonun gidecegi yon ve mesafe. Y ekseninde kaydirma icin (0, -100, 0) gibi bir deger girebilirsin.")]
    public Vector3 moveOffset = new Vector3(0f, -50f, 0f);

    [Tooltip("Git-gel hareketinin bir tur suresi.")]
    public float duration = 0.8f;

    private Tween slideTween;
    private bool isInitialized;
    private bool isPausedManually;

    private void Start()
    {
        slideTween = transform.DOLocalMove(transform.localPosition + moveOffset, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetAutoKill(false);

        isInitialized = true;

        if (!gameObject.activeInHierarchy || isPausedManually)
        {
            slideTween.Pause();
        }
    }

    private void OnEnable()
    {
        if (isInitialized && !isPausedManually && slideTween != null && slideTween.IsActive())
        {
            slideTween.Play();
        }
    }

    private void OnDisable()
    {
        if (slideTween != null && slideTween.IsActive())
        {
            slideTween.Pause();
        }
    }

    public void SetAnimationActive(bool isActive)
    {
        isPausedManually = !isActive;

        if (slideTween == null || !slideTween.IsActive()) return;

        if (isActive && gameObject.activeInHierarchy)
        {
            slideTween.Play();
        }
        else
        {
            slideTween.Pause();
        }
    }

    private void OnDestroy()
    {
        if (slideTween != null)
        {
            slideTween.Kill();
        }
    }
}