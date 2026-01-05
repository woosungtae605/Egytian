using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "MonsterStageSO", menuName = "WSTSO/MonsterStageSO")]
public class MonsterStageSO : StageSO
{
    public BattleSelectSO BattleSelectSO;
    public SelectBattle selectBattle;
    public override void BTNClick()
    {
        BattleSelectSO.SetCurrentBattle(selectBattle);
        base.BTNClick();
    }
}
