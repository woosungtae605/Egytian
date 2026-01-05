using System;
using System.Collections;
using UnityEngine;

public abstract class Enemy : MonoBehaviour, IDamageable, ITurnEndable, ITurnStartable, IGameStartable, IDeadable
{
    // EnemyHP와 EnemyAttack만들어줘야하는 곳
    // 턴 구독시키기

    [Header("SO")]
    public EnemySO enemySO;

    [Header("Component")]

    [Header("enemySKill")]
    [field: SerializeField] public EnemySkill enemySkill { get; private set; }

    [Header("enemyStatus")]

    private EnemyStatus enemyStatus = new EnemyStatus();
    public EnemyStatus Status => enemyStatus;

    public EnemyBinding enemyBinding { get; private set; }

    [field: SerializeField] public EnemyAttackMotion attackMotionCompo { get; private set; }

    public Action<bool> TurnEndAction;

    public virtual void Awake()
    {
        enemyBinding = GetComponentInChildren<EnemyBinding>();
        enemyBinding.Initialize(this);
    }

    private void OnEnable()
    {
        attackMotionCompo.OnStartDotWeen += enemyBinding.SensPointActiveFalse;
        attackMotionCompo.OnEndDotWeen += enemyBinding.SensPointActiveTrue;
        Status.OnValueChange += enemyBinding.TextUpdate;
        Status.OnValueChange += enemyBinding.SpriteUpdate;
        Status.OnValueChange += enemyBinding.SelectCardTypeImage;

        StatsSetting();
    }

    private void Start()
    {
        Status.Start();
    }

    private void OnDisable()
    {
        attackMotionCompo.OnStartDotWeen -= enemyBinding.SensPointActiveFalse;
        attackMotionCompo.OnEndDotWeen -= enemyBinding.SensPointActiveTrue;
        Status.OnValueChange -= enemyBinding.TextUpdate;
        Status.OnValueChange -= enemyBinding.SpriteUpdate;
        Status.OnValueChange -= enemyBinding.SelectCardTypeImage;
        enemyStatus.OnValueChange -= UpdateAttackMotionDamage;
    }
    private void UpdateAttackMotionDamage()
    {
        attackMotionCompo.EnemyDamageSetting(enemyStatus.Attack);
    }
    public void StatsSetting()
    {
        enemyStatus.OnValueChange += UpdateAttackMotionDamage;
        //foreach (ItemSO item in ItemInventory.Instance.itemInventory)
        //{
        //    if (item.ability == AbilityType.EnemyTurnUp)
        //        Status.UpgradeMaxTurn(item.itemPercent, UpgradeType.plus);
        //}
    }

    public virtual void TakeDamage(float damage)
    {
        float lastDamage = damage * (1 - enemyStatus.Defence);
        enemyStatus.UpgradeHp(-lastDamage, UpgradeType.plus);
        Debug.Log($"{gameObject.name} took {lastDamage} damage. Remaining HP: {enemyStatus.Hp}");
        if (enemyStatus.Hp <= 0)
        {
            enemyStatus.SetHp(0);
            Die();
        }
        StartCoroutine(CardTurn());
    }
    protected virtual void Die()
    {
        enemySkill.SkillTypeFind(skillKind.die, this);
        CardShowController.Instance.EndTurn();
    }

    private IEnumerator CardTurn()
    {
        GameManager.Instance.TurnEE();
        yield return new WaitForSeconds(1f);
        CardAttack.Instance.PlayerAttackTurn();
    }
    #region interface
    public void OnTakeDamage(float damage) => TakeDamage(damage);

    public virtual void TurnEnd()
    {
        if (enemyStatus.Turn <= 0f)
        {
            StartCoroutine(TurnEndLoading());
        }
        else
        {
            TurnEndAction?.Invoke(false);
        }
            enemySkill.SkillTypeFind(skillKind.turnEnd, this);
    }
    [ContextMenu("턴 앤드")]
    public void OnTurnEnd()
    {
        TurnEnd();
    }

    public IEnumerator TurnEndLoading()
    {
        Debug.Log("온턴엔드쪽정상");
        attackMotionCompo.AttackMotion();
        yield return new WaitForSeconds(1f);
        enemyStatus.SetTurn(enemyStatus.MaxTurn);

    }

    public virtual void TurnStart()
    {
        enemySkill.SkillTypeFind(skillKind.turnStart, this);

        TurnEndAction?.Invoke(false);
    }

    [ContextMenu("턴 스타트")]
    public void OnTurnStart()
    {
        TurnStart();
    }

    public void OnGameStart()
    {
        enemySkill.SkillTypeFind(skillKind.start, this);
    }

    [ContextMenu("죽음")]
    public void OnDead() => Die();
    #endregion
}
