using UnityEngine;

[CreateAssetMenu(fileName = "BenuSkillSO", menuName = "SkillSO/BenuSkillSO")]
public class BenuSkillSO : EnemySkillSO
{
    private bool canRevive;
    [SerializeField] private SkillTextAnimationSO animationSO;

    private void OnEnable()
    {
        canRevive = true;
        skillDescription = "Hp가 0이 될 시, 부활합니다";
    }
    public override void Skill(Enemy owner)
    {
        if(canRevive)
        {
            owner.Status.Initialize(owner.enemySO);
            canRevive = false;
            animationSO.PlayAnimation(owner.enemyBinding.skillText,"부활합니다", Color.red);
            skillDescription = "부활했습니다";
        }    
    }
}
