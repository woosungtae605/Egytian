using System.Collections;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpingCs : Enemy
{
    public SpingCsVisual spingCsVisual { get; private set; }
    public override void Awake()
    {
        spingCsVisual = GetComponent<SpingCsVisual>();
        spingCsVisual.Initialize(this);

        base.Awake();
    }

    public override void TurnStart()
    {
        enemySkill.SkillTypeFind(skillKind.turnStart, this);
    }

}
