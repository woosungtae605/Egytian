using UnityEngine;

[CreateAssetMenu(fileName = "HpRecoverSO", menuName = "SkillSO/HpRecoverSO")]
public class HpRecoverySO : EnemySkillSO
{
    public float recoveryAmount;
    public SkillTextAnimationSO animationSO;

    [SerializeField] private int maxCount;
    private int count = 0;

    private void OnEnable()
    {
        count = 0;
        skillDescription = $"{maxCount-count} 턴 후, hp {recoveryAmount} 회복";
    }
    public override void Skill(Enemy owner)
    {
        count++;
        if (count >= maxCount)
        {
            owner.Status.UpgradeHp(recoveryAmount, UpgradeType.plus);
            count = 0;
            animationSO.PlayAnimation(owner.enemyBinding.skillText, $"{recoveryAmount}", Color.green);
        }
        skillDescription = $"{maxCount - count} 턴 후, hp {recoveryAmount} 회복";
        Debug.Log(count);
    }
}
