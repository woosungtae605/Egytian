using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Stage : MonoBehaviour
{
    private Button myButton;
    [Header("이웃들")]
    public List<Stage> frontNeighbors { get; private set; } = new();
    public List<Stage> backNeighbors { get; private set; } = new();
    [Header("현재 상태")]
    public int NodeId { get; private set; }
    [field:SerializeField] public StageSO stageSo { get; private set; }
    public Vector2 nowTrans { get; private set; }
    public bool Open { get; private set; } = false;
    public bool cleared { get; private set; }
    [Header("라인렌더러")]

    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private Sprite clearSprite;
    private List<LineRenderer> activeLines = new();

    public Image stageImage { get; set;}

    private void Awake()
    {
        myButton = GetComponent<Button>();
        stageImage = GetComponent<Image>();
    }
    private void Start()
    {
        myButton.interactable = Open;
        if(backNeighbors.Count > 0)
        {
            if (backNeighbors[0].cleared)
            {
                stageImage.color = Color.black;
            }
        }
        if(cleared)
        {
            stageImage.color = Color.red;
        }

        if (stageSo.key == "boss")
        {
            transform.localScale = new Vector3(2,2,2);
            RectTransform rt = GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200, 200);
        }
        else if(stageSo.key == "middleBoss")
        {
            RectTransform rt = GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(150, 150);
        }
    }

    public void ChangeData(SaveStageData saveStageData)
    {
        NowTransChange(new Vector2(saveStageData.posX, saveStageData.posY));
        SetNodeID(saveStageData.nodeID);
        OpenMe(saveStageData.Open);
        cleared = saveStageData.Clear;
    }

    public void SetNodeID(int id)
    {
        NodeId = id;
    }
    public void SpawnLineRenderer()
    {
        for (int i = 0; i < frontNeighbors.Count; i++)
        {
            LineRenderer line;

            if (i < activeLines.Count)
            {
                line = activeLines[i];
                line.gameObject.SetActive(true);
            }
            else
            {
                line = Instantiate(lineRenderer, transform);
                line.transform.SetAsFirstSibling();
                line.useWorldSpace = true;
                activeLines.Add(line);
            }
            line.positionCount = 2;

            line.SetPosition(0, frontNeighbors[i].transform.position);
            line.SetPosition(1, transform.position);
        }
    }
    public void Reset()
    {
        NodeId = 0;
        // 1. 모든 라인 숨기기
        foreach (var line in activeLines)
        {
            line.gameObject.SetActive(false);
        }

        // 2. 이웃 리스트 비우기
        frontNeighbors.Clear();
        backNeighbors.Clear();

        // 3. 상태 리셋
        Open = false;
        cleared = false;
        myButton.interactable = false;
        myButton.onClick.RemoveAllListeners();
    }

    public void PutStage(StageSO so)
    {
        stageSo = so;
        if (stageSo == null)
        {
            Debug.LogError("stateSo 쪽이 비어있음");
        }
        myButton.onClick.RemoveAllListeners(); // 중복 방지
        myButton.onClick.AddListener(stageSo.BTNClick); // 버튼 누를때 이벤트 추가

        if (stageSo.stageimage != null)
            stageImage.sprite = stageSo.stageimage; // 스테이지 이미지 추가

        if (cleared)
        {
            stageImage.sprite = clearSprite;
        }
    }

    public void OpenMe(bool value)
    {
        Open = value;
        myButton.interactable = Open; // 누르기 가능 또는 불가능
    }

    public void OpenFrontNeighbor()
    {
        foreach (var neighbor in frontNeighbors)
        {
            neighbor.OpenMe(true);
            for (int i = 0; i < neighbor.backNeighbors.Count; i++)
            {
                neighbor.backNeighbors[i].OpenMe(false);
                neighbor.backNeighbors[i].cleared = true;
            }
        }
    }

    public void AddFrontNeighbor(Stage stage)
    {
        frontNeighbors.Add(stage);
    }
    public void AddBackNeighbor(Stage stage)
    {
        backNeighbors.Add(stage);
    }
    public void NowTransChange(Vector2 value)
    {
        nowTrans = value;
        transform.position = nowTrans;
    }
}
