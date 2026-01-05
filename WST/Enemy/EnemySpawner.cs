using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject baseEnemy;

    [SerializeField] private List<EnemySO> enemySOs;
    [SerializeField] private List<EnemySO> middleBossSOs;

    [SerializeField] private List<Enemy> bossList = new();
    private List<Enemy> bossPool = new();
    [SerializeField] private BattleSelectSO battleSelectSO;
    [field: SerializeField] public Enemy enemyCompo { get; set; }

    private int stageRound;
    private void Awake()
    {
        if(StageDataJson.Instance.LoadMap() != null)
        {
            stageRound = StageDataJson.Instance.LoadMap().stageRoundSave;
        }

        Debug.Log(stageRound);

        if(battleSelectSO.BaseEnemy)
        {
            EnemySpawn();
        }
        else if(battleSelectSO.MiddleBossEnemy)
        {
            MiddleBossSpawn();
        }
        else
        {
            BossInitialized();
            BossSpawn();
        }
    }
    private void BossInitialized()
    {
        foreach(Enemy enemy in bossList)
        {
            Enemy enemy2 = Instantiate(enemy, transform);
            enemy2.transform.position = transform.position;
            enemy2.gameObject.SetActive(false);
            bossPool.Add(enemy2);
        }
    }

    public void EnemySpawn()
    {
        GameObject enemy = Instantiate(baseEnemy, transform);
        enemy.transform.position = transform.position;
        EnemySkill enemy1 = enemy.GetComponent<EnemySkill>();
        enemyCompo = enemy.GetComponent<Enemy>();

        enemyCompo.enemySO = enemySOs[Random.Range(0, enemySOs.Count)];
        enemyCompo.Status.Initialize(enemyCompo.enemySO);
        foreach (ItemSO item in ItemInventory.Instance.itemInventory)
        {
            if (item.ability == AbilityType.EnemyTurnUp)
            {
                enemyCompo.Status.UpgradeMaxTurn(item.itemPercent, UpgradeType.plus);
                enemyCompo.Status.UpgradeTurn(item.itemPercent, UpgradeType.plus);
            }
        }

        UpgradeSpawn(enemyCompo);
        for (int i = 0; i < enemy1.skillCount; i++)
        {
            EnemyManager.Instance.PutSkill(enemy1);
        }
        enemy.SetActive(true);
    }
    public void MiddleBossSpawn()
    {
        GameObject enemy = Instantiate(baseEnemy, transform);
        enemy.transform.position = transform.position;
        EnemySkill enemy1 = enemy.GetComponent<EnemySkill>();
        enemyCompo = enemy.GetComponent<Enemy>();

        enemyCompo.enemySO = enemySOs[Random.Range(0, enemySOs.Count)];
        enemyCompo.Status.Initialize(enemyCompo.enemySO);
        foreach (ItemSO item in ItemInventory.Instance.itemInventory)
        {
            if (item.ability == AbilityType.EnemyTurnUp)
            {
                enemyCompo.Status.UpgradeMaxTurn(item.itemPercent, UpgradeType.plus);
                enemyCompo.Status.UpgradeTurn(item.itemPercent, UpgradeType.plus);
            }
        }
        UpgradeSpawn(enemyCompo);

        enemyCompo.enemySO = middleBossSOs[Random.Range(0, enemySOs.Count)];
        for (int i = 0; i < enemy1.skillCount; i++)
        {
            EnemyManager.Instance.PutSkill(enemy1);
        }
        enemy.SetActive(true);
    }
    public void BossSpawn()
    {
        if(bossList.Count <= 0)
        {
            Debug.Log("보스리스트가 비어있음");
            return;
        }
        int rand = Random.Range(0, bossList.Count);
        Enemy enemy = bossPool[rand];
        enemyCompo = enemy.GetComponent<Enemy>();
        enemyCompo.Status.Initialize(enemyCompo.enemySO);
        foreach (ItemSO item in ItemInventory.Instance.itemInventory)
        {
            if (item.ability == AbilityType.EnemyTurnUp)
            {
                enemyCompo.Status.UpgradeMaxTurn(item.itemPercent, UpgradeType.plus);
                enemyCompo.Status.UpgradeTurn(item.itemPercent, UpgradeType.plus);
            }
        }
        UpgradeSpawn(enemyCompo);
        enemy.gameObject.SetActive(true);
    }

    public void UpgradeSpawn(Enemy enemy)
    {
        enemy.Status.UpgradeAttack(1 + 0.1f * stageRound, UpgradeType.multiply);
        enemy.Status.UpgradeHp(1 + 0.5f * stageRound, UpgradeType.multiply);
    }
}
