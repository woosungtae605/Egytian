using UnityEngine;

public enum SelectBattle{baseEnemy, middleBoss, boss }
[CreateAssetMenu(fileName = "SelectScene", menuName = "WSTSO/SelectStage")]
public class BattleSelectSO : ScriptableObject
{
    [SerializeField] private SelectBattle currentBattle;
    public bool BaseEnemy => currentBattle == SelectBattle.baseEnemy;
    public bool MiddleBossEnemy => currentBattle == SelectBattle.middleBoss;
    public bool BossEnemy => currentBattle == SelectBattle.boss;

    public void SetCurrentBattle(SelectBattle battle)
    {
        currentBattle = battle;
    }
}
