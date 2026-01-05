using UnityEngine;

[CreateAssetMenu(fileName = "SpingCsSkillSO", menuName = "SkillSO/SpingCsSkillSO")]
public class SpingCsSkillSO : EnemySkillSO
{
    [SerializeField] private int maxCount;
    [SerializeField] private int count = 0;

    private void OnEnable()
    {
        count = 0;
    }
    public override void Skill(Enemy owner)
    {
        count++;
        if (count >= maxCount)
        {

            SpingCs spingCs = (SpingCs)owner;
            spingCs.spingCsVisual.EnemySkill();
            count = 0;
        }
        else
        {
            owner.TurnEndAction?.Invoke(false);
        }
    }
}
