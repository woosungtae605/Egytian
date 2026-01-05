using DG.Tweening;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "OnlyTextUpAnimeSO", menuName = "SkillAnimeSO/OnlyTextUpAnimeSO")]
public class OnlyTextUpAnimeSO : SkillTextAnimationSO
{
    [SerializeField] private float upValue;
    [SerializeField] private float upTime;
    [SerializeField] float scaleValue;
    [SerializeField] Vector2 position;
    public override void PlayAnimation(TextMeshProUGUI uiText, string text, Color color)
    {
        Vector2 rectTransform = uiText.rectTransform.anchoredPosition;
        Vector3 originalScale = uiText.rectTransform.localScale;

        uiText.rectTransform.anchoredPosition += position;
        uiText.color = color;
        uiText.text = text;

        Sequence seq = DOTween.Sequence();

        seq.Append(
            uiText.rectTransform
                .DOAnchorPos(Vector2.up * upValue, upTime)
                .SetRelative(true)
        );

        seq.Join(
            uiText.rectTransform
                .DOScale(originalScale * scaleValue, upTime)
        );

        seq.OnComplete(() =>
        {
            uiText.text = "";
            uiText.rectTransform.anchoredPosition = rectTransform;
            uiText.rectTransform.localScale = originalScale;
        });
    }
}
