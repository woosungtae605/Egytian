using UnityEngine;

public enum skillKind {start, turnEnd, turnStart, die }

public enum UpgradeType { multiply, plus}
public abstract class EnemySkillSO : ScriptableObject
{
    public skillKind mySkillType;
    public string title;
    public string skillDescription;

    public abstract void Skill(Enemy owner);
}
