using UnityEngine;

public class Ptah : Enemy
{
    [SerializeField] private PtahVisual ptahVisual;

    public override void Awake()
    {
        base.Awake();
        ptahVisual.Initialize(this);
    }
}
