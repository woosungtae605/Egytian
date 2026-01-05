using UnityEngine;

[CreateAssetMenu(fileName = "DamageReduceSO", menuName = "SkillSO/DamageReduceSO")]
public class DamageReduceSO : EnemySkillSO
{
    [Range(0f,1f)]public float damageReduce;

    private void OnEnable()
    {
        skillDescription = $"데미지 {100-(damageReduce * 100)}% 경감";
    }
    public override void Skill(Enemy owner)
    {
        Debug.Log("스킬작동 확인");
        owner.Status.SetDefence(1-damageReduce);
    }
}
