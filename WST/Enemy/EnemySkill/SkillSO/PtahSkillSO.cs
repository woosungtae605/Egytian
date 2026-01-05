using UnityEngine;

[CreateAssetMenu(fileName = "PtahSkillSO", menuName = "SkillSO/PtahSkillSO")]
public class PtahSkillSO : EnemySkillSO
{
    [SerializeField] private float takeDamagePercent;
    [SerializeField] private float takeDamagePercentUp;
    [SerializeField] private float hpRecover;

    public SkillTextAnimationSO animationSO;

    [field: SerializeField] public int maxCount { get; private set; }
    public int count { get; private set; } = 0;
    private void OnEnable()
    {
        count = 0;
        skillDescription = $"프타는 타입에 따라 쓰는 스킬이 달라집니다 {maxCount - count}턴 후, 타입 변경";
    }

    public override void Skill(Enemy owner)
    {
        count++;

        if (count >= maxCount)
        {
            owner.Status.SetDefence(0);
            owner.Status.RandType();

            if (owner.Status.cardType == CardType.Fire)
            {
                skillDescription = $"불 타입 : 공격 턴이 0이 됩니다 {maxCount - count}턴 후, 타입 변경";
                animationSO.PlayAnimation(owner.enemyBinding.skillText, "공격 턴 0 변경", Color.red);
                owner.Status.SetTurn(0);
            }
            else if (owner.Status.cardType == CardType.Water)
            {
                skillDescription = $"물 타입 : 체력을{hpRecover} 회복합니다 {maxCount - count}턴 후, 타입 변경";
                animationSO.PlayAnimation(owner.enemyBinding.skillText, $"체력 {hpRecover}+", Color.blue);
                owner.Status.UpgradeHp(hpRecover, UpgradeType.plus);
            }
            else if (owner.Status.cardType == CardType.Ground)
            {
                skillDescription = $"땅 타입 : 받는 피해량이 {takeDamagePercent * 100}% 줄어듭니다 {maxCount - count}턴 후, 타입 변경";
                animationSO.PlayAnimation(owner.enemyBinding.skillText, $"받는 피해량 {takeDamagePercent * 100}% 감소", Color.gray);
                owner.Status.UpgradeDefence(0.5f, UpgradeType.plus);
            }
            else
            {
                skillDescription = $"하늘 타입 : 받는 피해량이 {takeDamagePercentUp * 100}% 증가합니다 {maxCount - count}턴 후, 타입 변경";
                animationSO.PlayAnimation(owner.enemyBinding.skillText, $"받는 피해량 {takeDamagePercentUp * 100}% 증가", Color.cyan);
                owner.Status.UpgradeDefence(-takeDamagePercentUp, UpgradeType.plus);
            }
            count = 0;
        }

        if (owner.Status.cardType == CardType.Fire)
        {
            skillDescription = $"불 타입 : 공격 턴이 0이 됩니다 {maxCount - count}턴 후, 타입 변경";
        }
        else if (owner.Status.cardType == CardType.Water)
        {
            skillDescription = $"물 타입 : 체력을{hpRecover} 회복합니다 {maxCount - count}턴 후, 타입 변경";
        }
        else if (owner.Status.cardType == CardType.Ground)
        {
            skillDescription = $"땅 타입 : 받는 피해량이 {takeDamagePercent * 100}% 줄어듭니다 {maxCount - count}턴 후, 타입 변경";
        }
        else
        {
            skillDescription = $"하늘 타입 : 받는 피해량이 {takeDamagePercentUp}% 증가합니다 {maxCount - count}턴 후, 타입 변경";
        }
    }
}
