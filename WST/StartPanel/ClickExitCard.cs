using UnityEngine;

public class ClickExitCard : MonoBehaviour, IClickCard
{
    public void OnClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
