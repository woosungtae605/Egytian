using System.IO;
using UnityEngine;

public class StageDataJson : MonoSingleton<StageDataJson>
{
    private string saveFolderPath;
    private string stageSavePath;
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(this);

        saveFolderPath = Path.Combine(Application.persistentDataPath, "SaveData");
        if (!Directory.Exists(saveFolderPath))
        {
            Directory.CreateDirectory(saveFolderPath);
        }
        stageSavePath = Path.Combine(saveFolderPath, "stageData.json");
        Debug.Log("내 세이브 경로: " + saveFolderPath);
    }
    public void SaveStageData(SaveMapData mapData)
    {
        string json = JsonUtility.ToJson(mapData);
        File.WriteAllText(stageSavePath, json);
        Debug.Log("스테이지 맵 저장 완료!");
    }
    public SaveMapData LoadMap()
    {
        if (File.Exists(stageSavePath))
        {
            string json = File.ReadAllText(stageSavePath);
            SaveMapData saveMapData = JsonUtility.FromJson<SaveMapData>(json);
            return saveMapData;
        }
        Debug.Log("저장된 스테이지 없음");
        return null;
    }
    [ContextMenu("스테이지 초기화")]
    public void ResetMap()
    {
        if (File.Exists(stageSavePath))
        {
            File.Delete(stageSavePath);
            Debug.Log("세이브 파일 삭제 완료. 맵이 초기화됩니다.");
        }
    }
}
