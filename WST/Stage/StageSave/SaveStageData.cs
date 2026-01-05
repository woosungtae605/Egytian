using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveStageData
{
    public int nodeID;
    public List<int> frontNeighborIDs = new List<int>();
    public string stageSoKey;
    public float posX, posY;
    public bool Open;
    public bool Clear;
}
