using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoSingleton<MapGenerator>
{
    public int saveRound = 0;
    public int saveStageRound = 0;
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);
        SaveMapData saveMap = StageDataJson.Instance.LoadMap();
        if (saveMap != null)
        {
            saveRound = saveMap.stageRoundSave;
            saveStageRound = saveMap.ministageRoundSave;
        }
    }

    public void ResetMapRound()
    {
        saveRound = 0;
        saveStageRound = 0;
    }

    public void NextStage()
    {
        SaveMapData saveMapData = StageDataJson.Instance.LoadMap();

        if (saveMapData == null) return;

        List<SaveStageData> openedStages = new List<SaveStageData>();
        foreach (var s in saveMapData.stageDataList)
        {
            if (s.Open)
                openedStages.Add(s);
        }

        foreach (var stageData in openedStages)
        {
            stageData.Clear = true;
            stageData.Open = false;

            if (stageData.frontNeighborIDs.Count > 0)
            {
                for (int i = 0; i < stageData.frontNeighborIDs.Count; i++)
                {
                    int nextId = stageData.frontNeighborIDs[i];

                    foreach (var stageData2 in saveMapData.stageDataList)
                    {
                        if (stageData2.nodeID == nextId)
                        {
                            stageData2.Open = true;
                            Debug.Log($"{stageData2.stageSoKey}");
                            Debug.Log($"{stageData2.Clear}");
                        }
                    }
                }
                saveMapData.ministageRoundSave++;
                saveMapData.stageRoundSave = saveRound;
                saveStageRound++;
                StageDataJson.Instance.SaveStageData(saveMapData);
            }
            else
            {
                saveRound++;
                saveStageRound = 0;
                SaveMapData saveMapData1 = StageDataJson.Instance.LoadMap();
                saveMapData1.stageRoundSave++;
                saveMapData1.ministageRoundSave = 0;
                StageDataJson.Instance.SaveStageData(saveMapData1);

                StageDataJson.Instance.ResetMap();
            }
        }
    }
}
