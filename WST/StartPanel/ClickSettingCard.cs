using UnityEngine;

public class ClickSettingCard : MonoBehaviour, IClickCard
{
    public void OnClick()
    {
        FadeManager.Instance.FadeOut("SettingScene");
    }
}
