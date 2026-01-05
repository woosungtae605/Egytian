using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class EnemySkillDescriptionUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject informationPanelPrefab;
    private GameObject informationPanel;

    [SerializeField] private PlayerInputSO playerInput;
    [SerializeField] private EnemyBinding enemyBinding;

    private Canvas canvas;

    private RectTransform rect;

    private bool isShow = false;

    private void Start()
    {
        Canvas canvas = GameObject.Find("ItemDescription Canvas").GetComponent<Canvas>();
        this.canvas = canvas.rootCanvas;

        informationPanel = Instantiate(informationPanelPrefab, this.canvas.transform);
        rect = informationPanel.GetComponent<RectTransform>();
        //TextMeshProUGUI 찾기
        TextMeshProUGUI[] tmps = informationPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
        tmps[0].text = enemyBinding.enemy.enemySO.enemyName;
        tmps[1].text = enemyBinding.enemy.enemySkill.enemySkills[0].skillDescription;
        informationPanel.SetActive(false);
    }
    private void Update()
    {
        if (!isShow) return;

        RectTransform canvasRect = (RectTransform)canvas.transform;

        Vector3 worldPos;

        // Screen → World 변환
        RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect,
            playerInput.mousePos,          // 스크린 좌표 (마우스)
            canvas.worldCamera,            // Screen Space - Camera / World Space면 카메라 넣기
            out worldPos
        );

        // 살짝 오프셋 주고 싶으면
        Vector3 offset = new Vector3(0.5f, 0.5f, 0f); // 적당히 조정
        rect.position = worldPos + offset;

        bool right = playerInput.mousePos.x >= Screen.width * 0.5f;

        // 피벗 변경 (툴팁이 화면 밖으로 안나가게)
        rect.pivot = new Vector2(right ? 1f : 0f, 0.5f);

        // 방향 따라 오프셋 조정
        Vector3 offset1 = right
            ? new Vector3(-0.5f, 0.3f, 0f)
            : new Vector3(0.5f, 0.3f, 0f);

        rect.position = worldPos + offset;
    }

    public void InformationPanelActive(bool value)
    {
        informationPanel.SetActive(value);
        isShow = value;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        informationPanel.SetActive(true);
        Debug.Log("작동");
        isShow = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        informationPanel.SetActive(false);
        Debug.Log("작동2");
        isShow = false;
    }
}
