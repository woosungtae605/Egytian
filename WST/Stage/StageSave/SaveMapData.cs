using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[System.Serializable]

public class SaveMapData
{
    public List<SaveStageData> stageDataList = new();
    public int stageRoundSave;
    public int ministageRoundSave;
}
