using UnityEngine;

[CreateAssetMenu(fileName = "PlayerHpDecreaseSkillSO", menuName = "SkillSO/PlayerHpDecreaseSkillSO")]
public class PlayerHpDecreaseSkillSO : EnemySkillSO
{
    public int Damage;
    [SerializeField] private int maxCount;
    public SkillTextAnimationSO animationSO;
    private int count = 0;

    private void OnEnable()
    {
        count = 0;
        skillDescription = $"{maxCount - count} 턴 후, 플레이어의 Hp가 {Damage} 깎입니다";
    }
    public override void Skill(Enemy owner)
    {
        count++;
        if (count >= maxCount)
        {
            PlayerHP.Instance.OnTakeDamage(Damage);
            animationSO.PlayAnimation(owner.enemyBinding.skillText, $"플레이어 {Damage} 받음", Color.red);
            count = 0;
        }
        skillDescription = $"{maxCount - count} 턴 후, hp {Damage} 받음";
    }
}
