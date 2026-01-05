using DG.Tweening;
using UnityEngine;

public class StartUICardMove : MonoBehaviour
{

    [Header("Dotween Setting")]
    [Header("card scale up")]
    [SerializeField] private float upScale;
    [SerializeField] private float upScaleTime;
    [SerializeField] private int currentNum;

    private StartUICard startUiCard;

    private void Awake()
    {
        startUiCard = GetComponentInParent<StartUICard>();
    }

    public void PointerEnterScaleUp()
    {
        transform.DOScale(1 + upScale, upScaleTime);
    }

    public void PointerExitScaleDown()
    {
        transform.DOScale(1, upScaleTime);
    }


}
