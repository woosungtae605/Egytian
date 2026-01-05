using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class StageSelect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 originalScale;

    [SerializeField] private float pointerScaleValue = 1.1f;
    [SerializeField] private float scaleTime = 0.25f;
    private Stage stage;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void Start()
    {
        stage = GetComponent<Stage>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (stage.cleared) return;
        transform.DOScale(originalScale * pointerScaleValue, scaleTime)
            .SetEase(Ease.OutCubic);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(originalScale, scaleTime)
            .SetEase(Ease.OutCubic);
    }
}
