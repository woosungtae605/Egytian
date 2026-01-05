using System.Collections.Generic;
using UnityEngine;

public class EnemySkill : MonoBehaviour
{
    [Header("enemySKill")]
    [field: SerializeField] public List<EnemySkillSO> enemySkills { get; private set; } = new();
    [field:SerializeField] public int skillCount { get; private set; }

    private void Awake()
    {
        for (int i = 0; i < skillCount; i++)
        {
            AddSkill(EnemyManager.Instance.PutSkill(this));
        }
    }

    public void AddSkill(EnemySkillSO enemySkillSO)
    {
        enemySkills.Add(enemySkillSO);
    }
    public void SkillTypeFind(skillKind skill, Enemy enemy)
    {

        for (int i = 0; i < enemySkills.Count; i++)
        {
            var s = enemySkills[i];
            if (s.mySkillType == skill)
            {
                s.Skill(enemy);
            }
        }
    }
}