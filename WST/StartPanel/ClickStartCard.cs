using UnityEngine;

public class ClickStartCard : MonoBehaviour, IClickCard
{
    [SerializeField] private GameDataResetter dataResetter;
    public void OnClick()
    {
        dataResetter.ResetAllData();
        FadeManager.Instance.FadeOut("Stage");
    }
}
