using System.Collections.Generic;
using UnityEngine;

public class StageSpawn : MonoBehaviour
{
    [Header("Stage So")]
    [SerializeField] private Stage stage; // 프리펩 넣는 곳
    [Header("Stage Count")]
    [SerializeField] private int middleBossWayCount; // 중간보스까지 가는데 생성되는 노드들
    [SerializeField] private int bossWayCount; // 보스까지 가는데 생성되는 노드들
    [Header("StageType So")]
    [SerializeField] private StageSO[] stageSoList; // 일반 스테이지 담는 곳
    [SerializeField] private StageSO bossStage; 
    [SerializeField] private StageSO middleBossStage;
    [Header("Spacing position")]
    [SerializeField] private float spacingVertical; // 세로 띄우기 간격
    [SerializeField] private float spacingHorizontal; // 가로 띄우기 간격
    
    private List<Stage> lastStage = new(); // 지난 스테이지들 담는 곳
    private Stack<Stage> allStage = new();

    private bool canBranch = true; // 가지치기가 되나요?
    private int dontAppearThisStage; // 가지치기때 두개 다 똑같은 스테이지인거 예방하도록 만든거임

    [SerializeField] private float padding; // 카메라 x축에서 얼마만큼 떨어지게 할 것인지

    private List<int> stageAppear = new();

    float worldMinX = 0;
    float worldMaxX = 0;
    float randXMax = 0;
    float randYMax = 0;
    bool flip = false;

    int stageId = 0;
    private void Awake()
    {
        Initialize();
        float zDistance = 0 - Camera.main.transform.position.z;

        worldMinX = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, zDistance)).x + padding;
        worldMaxX = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, zDistance)).x - padding / 2;

        SaveMapData saveMapData = StageDataJson.Instance.LoadMap();
        if(saveMapData != null)
        {
            LoadMap(saveMapData);
            Debug.Log("맵 로드");
        }
        else
        {
            RandSpawnMap();
        }
    }

    private void OnEnable()
    {

        for(int i = 0; i < stageSoList.Length; i++)
        {
            if (i != 0)
            {
                stageSoList[i].Clicked += MapGenerator.Instance.NextStage;
            }
        }
    }

    private void OnDisable()
    {
        for (int i = 0; i < stageSoList.Length; i++)
        {
            if (i != 0)
            {
                stageSoList[i].Clicked -= MapGenerator.Instance.NextStage;
            }
        }
    }
    private void Initialize()
    {
        for(int i = 0; i < middleBossWayCount+bossWayCount+3; i++)
        {
            Stage stagee = Instantiate(stage, transform);
            stagee.gameObject.SetActive(false);
            allStage.Push(stagee);
        }
    }

    public void StageAppear()
    {
        stageAppear.Clear();

        for(int i = 0; i < middleBossWayCount + bossWayCount; i++)
        {
            if(i < 0.25 * (middleBossWayCount + bossWayCount))
            {
                stageAppear.Add(1);
            }
            else
            {
                stageAppear.Add(0);
            }
        }
    }

    public int PopStageAppear()
    {
        int rand = Random.Range(0, stageAppear.Count);
        int save = stageAppear[rand];
        stageAppear.RemoveAt(rand);
        return save;
    }
    private void PushStage(Stage stage)
    {
        stage.Reset();
        stage.gameObject.SetActive(false);
        allStage.Push(stage);
    }
    private Stage PopStage()
    {
        if(allStage.Count < 1)
        {
            Initialize();
        }
        Stage stage = allStage.Pop();
        stage.gameObject.SetActive(true);
        return stage;
    }

    public void RandSpawnMap()
    {
        #region 처음 시작 초기화 코드
        foreach (Stage oldNode in GetComponentsInChildren<Stage>())
        {
            PushStage(oldNode);
        }
        stageId = 0;
        lastStage.Clear();
        flip = false;
        StageAppear();
        #endregion

        #region 처음 시작 노드
        Stage startNode = PopStage();
        startNode.SetNodeID(stageId++);
        startNode.OpenMe(true);
        startNode.NowTransChange(new Vector2(worldMinX, -7));
        startNode.PutStage(stageSoList[0]);
        lastStage.Add(startNode); // 이전 층 리스트에 시작 노드 추가
        startNode.stageImage.color = Color.black;
        #endregion
        #region 중간보스 전까지의 모든 노드
        for (int i = 0; i < middleBossWayCount; i++)
        {

            List<Stage> currentStage = new(); // 현재 스테이지들
            int randBranch = Random.Range(0, 10); // 가지치기 확률
            int randStage = PopStageAppear();

            if (randBranch < 3 && canBranch)
            {
                randBranch = 2;
                canBranch = false;
            }
            else
            {
                randBranch = 1;
                canBranch = true;
            }
            for (int j = 0; j < randBranch; j++)
            {

                Stage stage1 = PopStage();
                stage1.SetNodeID(stageId++);
                RandTrans(stage1, j);
                stage1.PutStage(stageSoList[randStage]);
                currentStage.Add(stage1);
                dontAppearThisStage = randStage;

                while(true)
                {
                    if(randStage == dontAppearThisStage)
                    {
                        randStage = Random.Range(0, stageSoList.Length);
                    }
                    else
                    {
                        break;
                    }
                }

            }
            if (lastStage != null)
            {
                foreach (var lasStages in lastStage)
                {
                    foreach (var currStage in currentStage)
                    {
                        lasStages.AddFrontNeighbor(currStage);
                    }
                }
            }
            if (currentStage != null)
            {
                foreach (var lasStages in lastStage)
                {
                    foreach (var currStage in currentStage)
                    {
                        currStage.AddBackNeighbor(lasStages);
                    }
                }
            }
            lastStage.Clear();
            foreach (var current in currentStage)
            {
                lastStage.Add(current);
            }
        }
        #endregion
        #region 중간보스 노드
        Stage middleBossNode = PopStage();
        middleBossNode.SetNodeID(stageId++);
        RandTrans(middleBossNode, 0);
        middleBossNode.PutStage(middleBossStage);
        foreach (var lasStages in lastStage)
        {
            lasStages.AddFrontNeighbor(middleBossNode);

        }
        foreach (var lasStages in lastStage)
        {
            middleBossNode.AddBackNeighbor(lasStages);
        }
        lastStage.Clear();
        lastStage.Add(middleBossNode);
        #endregion

        #region 보스 전까지의 모든 노드
        for (int i = 0; i < bossWayCount; i++)
        {
            List<Stage> currentStage = new(); // 현재 스테이지들
            int randStage = PopStageAppear(); // 스테이지 랜덤
            int randBranch = Random.Range(0, 10); // 가지치기 확률

            if (randBranch < 3 && canBranch)
            {
                randBranch = 2;
                canBranch = false;
            }
            else
            {
                randBranch = 1;
                canBranch = true;
            }
            for (int j = 0; j < randBranch; j++)
            {
                Stage stage1 = PopStage();
                stage1.SetNodeID(stageId++);
                RandTrans(stage1, j);
                stage1.PutStage(stageSoList[randStage]);
                dontAppearThisStage = randStage;
                currentStage.Add(stage1);
                while (true)
                {
                    if (randStage == dontAppearThisStage)
                    {
                        randStage = Random.Range(0, stageSoList.Length);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            if (lastStage != null)
            {
                foreach (var lasStages in lastStage)
                {
                    foreach (var currStage in currentStage)
                    {
                        lasStages.AddFrontNeighbor(currStage);
                    }
                }
            }
            if (currentStage != null)
            {
                foreach (var lasStages in lastStage)
                {
                    foreach (var currStage in currentStage)
                    {
                        currStage.AddBackNeighbor(lasStages);
                    }
                }
            }
            lastStage.Clear();
            foreach (var current in currentStage)
            {
                lastStage.Add(current);
            }
        }
        #endregion
        #region 보스 노드
        Stage bossNode = PopStage();
        bossNode.SetNodeID(stageId++);
        RandTrans(bossNode, 0);
        bossNode.PutStage(bossStage);
        foreach (var lasStages in lastStage)
        {
            lasStages.AddFrontNeighbor(bossNode);

        }
        foreach (var lasStages in lastStage)
        {
            bossNode.AddBackNeighbor(lasStages);
        }
        lastStage.Clear();
        lastStage.Add(bossNode);
        #endregion
        foreach (Stage node in GetComponentsInChildren<Stage>())
        {
            if (node.gameObject.activeSelf)
            {
                node.SpawnLineRenderer();
            }
        }
        SaveMap();
    }
    private void LoadMap(SaveMapData saveData)
    {
        Dictionary<int, Stage> stageDic = new();
        foreach (var savestage in saveData.stageDataList)
        {
            Stage stage = PopStage();
            stage.ChangeData(savestage);
            stage.PutStage(FindStageSO(savestage.stageSoKey));
            stageDic[stage.NodeId] = stage;
        }
        MapGenerator.Instance.saveRound = saveData.stageRoundSave;

        foreach(SaveStageData saveStage in saveData.stageDataList)
        {
            Stage stage = stageDic[saveStage.nodeID];
            foreach(int id in saveStage.frontNeighborIDs)
            {
                stage.AddFrontNeighbor(stageDic[id]);
                stageDic[id].AddBackNeighbor(stage);
            }
        }

        foreach(Stage stage1 in stageDic.Values)
        {
            stage1.SpawnLineRenderer();
        }
    }

    private void SaveMap()
    {
        SaveMapData mapData = new();
        foreach(Stage stage in GetComponentsInChildren<Stage>())
        {
            SaveStageData saveStageData = ChangeStage(stage);
            mapData.stageDataList.Add(saveStageData);
            
        }
        mapData.stageRoundSave = MapGenerator.Instance.saveRound;
        StageDataJson.Instance.SaveStageData(mapData);
        Debug.Log("맵 세이브 완료");
    }

    private StageSO FindStageSO(string key)
    {
        if (key == bossStage.key) return bossStage;
        if (key == middleBossStage.key) return middleBossStage;

        foreach(var stage in stageSoList)
        {
            if (key == stage.key) return stage;
        }
        Debug.LogError("StageSO 키 값이 없음");
        return null;
    }

    private SaveStageData ChangeStage(Stage stage)
    {
        SaveStageData saveStageData = new();
        saveStageData.nodeID = stage.NodeId;
        foreach(var stageNeighbor in stage.frontNeighbors)
        {
            saveStageData.frontNeighborIDs.Add(stageNeighbor.NodeId);
        }
        saveStageData.Open = stage.Open;
        saveStageData.posX = stage.nowTrans.x;
        saveStageData.posY = stage.nowTrans.y;
        saveStageData.stageSoKey = stage.stageSo.key;
        saveStageData.Clear = stage.cleared;
        return saveStageData;
    }

    public void RandTrans(Stage stage1, int i)
    {
        if(canBranch)
        {
            float randX = Random.Range(-2f, 2f);
            float randY = Random.Range(-1f, 1f);
            randXMax += randX;
            randYMax += randY;
            randXMax = Mathf.Clamp(randXMax, -2f, 2f);
            randYMax = Mathf.Clamp(randYMax, -2f, 2f);
            if (!flip)
            {
                if (lastStage[0].nowTrans.x + randXMax + spacingHorizontal > worldMaxX)
                {
                    spacingVertical += 7;
                    stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 + randYMax) + new Vector2(0, spacingVertical));
                    flip = true;
                }
                else
                {
                    stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 + randYMax) + new Vector2(randXMax + spacingHorizontal, spacingVertical));
                }

            }
            else
            {
                if (lastStage[0].nowTrans.x + randXMax - spacingHorizontal < worldMinX)
                {
                    spacingVertical += 7;
                    stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 + randYMax) + new Vector2(0, spacingVertical));
                    flip = false;
                }
                else
                {
                    stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 + randYMax) + new Vector2(randXMax - spacingHorizontal, spacingVertical));
                }
            }
        }
        else
        {
            if(i == 0)
            {
                if (!flip)
                {
                    if (lastStage[0].nowTrans.x + randXMax + spacingHorizontal > worldMaxX)
                    {
                        spacingVertical += 7;
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count-1].nowTrans.x, -7 + 2) + new Vector2(0, spacingVertical));
                        flip = true;
                    }
                    else
                    {
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 + 2) + new Vector2(randXMax + spacingHorizontal, spacingVertical));
                    }

                }
                else
                {
                    if (lastStage[0].nowTrans.x + randXMax - spacingHorizontal < worldMinX +1)
                    {
                        spacingVertical += 7;
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 + 2) + new Vector2(0, spacingVertical));
                        flip = false;
                    }
                    else
                    {
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 + 2) + new Vector2(randXMax - spacingHorizontal, spacingVertical));
                    }
                }
            }
            else
            {
                if (!flip)
                {
                    if (lastStage[0].nowTrans.x + randXMax + spacingHorizontal > worldMaxX )
                    {
                        spacingVertical += 7;
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 - 2) + new Vector2(0, spacingVertical));
                        flip = true;
                    }
                    else
                    {
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 - 2) + new Vector2(randXMax + spacingHorizontal, spacingVertical));
                    }

                }
                else
                {
                    if (lastStage[0].nowTrans.x + randXMax - spacingHorizontal < worldMinX+1)
                    {
                        spacingVertical += 7;
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 - 2) + new Vector2(0, spacingVertical));
                        flip = false;
                    }
                    else
                    {
                        stage1.NowTransChange(new Vector2(lastStage[lastStage.Count - 1].nowTrans.x, -7 - 2) + new Vector2(randXMax - spacingHorizontal, spacingVertical));
                    }
                }
            }
        }
    }
}
