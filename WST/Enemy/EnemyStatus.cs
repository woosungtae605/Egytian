using System;
using UnityEngine;
public enum StateType
{

    Hp,
    Attack,
    Turn,
    Defence
}

public class EnemyStatus
{
    public float MaxHp { get; private set; }
    public float Hp { get; private set; }
    public float Attack { get; private set; }
    public int MaxTurn { get; set; }
    public float Turn { get; private set; }
    public float Defence { get; private set; }
    public CardType cardType { get; private set; }

    public event Action OnValueChange;

    public void Initialize(EnemySO enemySO)
    {
        MaxHp = enemySO.Hp;
        Hp = MaxHp;
        Attack = enemySO.Attack;
        MaxTurn = enemySO.turn;
        Turn = MaxTurn;
        Defence = enemySO.Defence;
        cardType = enemySO.cardType;
        OnValueChange?.Invoke();
    }
    public void Start()
    {
        OnValueChange?.Invoke();
    }

    #region enemy Set
    public void SetHp(float hp)
    {
        Hp = hp;
        Hp = Mathf.Clamp(Hp, 0, MaxHp);
        OnValueChange?.Invoke();
    }
    public void SetAttack(float attack)
    {
        Attack = attack;
        OnValueChange?.Invoke();
    }
    public void SetTurn(int turn)
    {
        Turn = turn;
        Turn = Mathf.Clamp(Turn, 0, MaxTurn);
        OnValueChange?.Invoke();
    }
    public void SetDefence(float defence)
    {
        Defence = defence;
        OnValueChange?.Invoke();
    }
    #endregion

    #region enemy Upgrade

    public void ChangeType(CardType cardType)
    {
        this.cardType = cardType;
    }

    public void RandType()
    {
        int rand = UnityEngine.Random.Range(0, 4);
        if (rand == 0)
        {
            ChangeType(CardType.Fire);
        }
        else if (rand == 1)
        {
            ChangeType(CardType.Water);
        }
        else if (rand == 2)
        {
            ChangeType(CardType.Ground);
        }
        else
        {
            ChangeType(CardType.Sky);
        }
    }
    public void UpgradeHp(float hp, UpgradeType upgradeType)
    {
        if (upgradeType == UpgradeType.multiply)
        {
            Hp *= hp;
        }
        if (upgradeType == UpgradeType.plus)
        {
            Hp += hp;
        }
        if(Hp <= 0)
        {
            Hp = 0;
        }
        OnValueChange?.Invoke();
    }
    public void UpgradeAttack(float attack, UpgradeType upgradeType)
    {
        if (upgradeType == UpgradeType.multiply)
        {
            Attack *= attack;
        }
        if (upgradeType == UpgradeType.plus)
        {
            Attack += attack;
        }
        if(Attack <= 0)
        {
            Attack = 0;
        }
        OnValueChange?.Invoke();
    }

    public void UpgradeTurn(int turn, UpgradeType upgradeType)
    {
        if (upgradeType == UpgradeType.multiply)
        {
            Turn *= turn;
        }
        if (upgradeType == UpgradeType.plus)
        {
            Turn += turn;
        }
        if(Turn <= 0)
        {
            Turn = 0;
        }
        OnValueChange?.Invoke();
    }
    public void UpgradeMaxTurn(int maxTurn, UpgradeType upgradeType)
    {
        if(upgradeType == UpgradeType.multiply)
        {
            MaxTurn *= maxTurn;
        }
        if(upgradeType == UpgradeType.plus)
        {
            MaxTurn += maxTurn;
        }
        OnValueChange?.Invoke();
    }
    public void UpgradeDefence(float defence, UpgradeType upgradeType)
    {
        if (upgradeType == UpgradeType.multiply)
        {
            Defence *= defence;
        }
        if (upgradeType == UpgradeType.plus)
        {
            Defence += defence;
        }
        OnValueChange?.Invoke();
    }
    #endregion
}