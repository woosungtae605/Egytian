using UnityEngine;

public class SceneLoad : MonoBehaviour
{
    public void LoadScene()
    {
        FadeManager.Instance.FadeOut("Stage");
    }
}
