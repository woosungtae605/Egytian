using TMPro;
using UnityEngine;

public abstract class SkillTextAnimationSO : ScriptableObject
{
    public abstract void PlayAnimation(TextMeshProUGUI uiText,string text, Color color);
}
