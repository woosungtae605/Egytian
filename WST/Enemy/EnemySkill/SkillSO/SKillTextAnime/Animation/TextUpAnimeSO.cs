using DG.Tweening;
using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "TextUpAnimeSO", menuName = "SkillAnimeSO/TextUpAnimeSO")]
public class TextUpAnimeSO : SkillTextAnimationSO
{
    public override void PlayAnimation(TextMeshProUGUI uiText, string text, Color color)
    {
        Vector2 rectTransform = uiText.rectTransform.anchoredPosition;
        uiText.rectTransform.anchoredPosition -= new Vector2(1, 3f);
        uiText.color = color;
        uiText.text = text;
        uiText.rectTransform.DOJumpAnchorPos(Vector2.up * 250, 170, 1, 1.3f).SetRelative(true)
            .OnComplete(() => { uiText.text = ""; uiText.rectTransform.anchoredPosition = rectTransform; });
    }
}
