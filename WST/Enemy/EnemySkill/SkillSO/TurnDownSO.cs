using UnityEngine;

[CreateAssetMenu(fileName = "TurnDownSO", menuName = "SkillSO/TurnDownSO")]
public class TurnDownSO : EnemySkillSO
{
    public int turnDown;
    private void OnEnable()
    {
        skillDescription = $"처음 적의 공격까지 걸리는 턴이 {turnDown} 감소됩니다";
    }
    public override void Skill(Enemy owner)
    {
        owner.Status.UpgradeTurn(turnDown, UpgradeType.plus);
    }
}
