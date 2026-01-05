using UnityEngine;

public class Benu : Enemy
{
    [SerializeField] private BenuVisual benuVisual;
    private bool OneMoreTime;

    public override void Awake()
    {
        OneMoreTime = false;
        base.Awake();
        benuVisual.Initialize(this);
    }

    protected override void Die()
    {
        base.Die();
        if(!OneMoreTime)
        {
            benuVisual.BenuSkillTxtHeal();
            OneMoreTime = true;
        }
    }
}
