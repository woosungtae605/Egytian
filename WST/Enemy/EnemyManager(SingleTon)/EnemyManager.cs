using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class EnemyManager : MonoSingleton<EnemyManager>
{
    public List<EnemySkillSO> enemySkills;
    private int rand = 0;
    public EnemySkillSO PutSkill(EnemySkill enemySkill)
    {
        if (enemySkills == null)
        {
            Debug.Log("½ÇÈ·µÊ");
            return null;
        }
        while (true)
        {
            rand = Random.Range(0, enemySkills.Count);
            if (enemySkill.enemySkills.Count >= enemySkills.Count)
            {
                return null;
            }
            else if (enemySkill.enemySkills.Contains(enemySkills[rand]))
            {
                continue;
            }
            break;
        }
        return enemySkills[rand];
    }
}
