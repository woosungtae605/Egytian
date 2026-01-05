using UnityEngine;
using UnityEngine.UI;

public class ClickContinueCard : MonoBehaviour, IClickCard
{
    public void OnClick()
    {
        if (StageDataJson.Instance.LoadMap() == null) return;

        ItemInventory.Instance.LoadData();
        StageDataJson.Instance.LoadMap();
        FadeManager.Instance.FadeOut("Stage");
    }

    private void Start()
    {
        if(StageDataJson.Instance.LoadMap() == null)
        {
            Debug.Log("dasd");
            Image image = GetComponent<Image>();

            image.color = Color.gray;
        }
    }
}
