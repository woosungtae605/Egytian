using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EnemySkillDescription : MonoBehaviour
{
    [SerializeField] private GameObject _btnInstantiate;
    [SerializeField] private GameObject button;
    [SerializeField] private TextMeshProUGUI enemySkillTxt;
    private Enemy enemy;
    private EnemySkillSO skillSO;

    private void Start()
    {
        enemy = GetComponentInParent<Enemy>();
        Initialized();
    }
    public void Initialized()
    {
        foreach(var enemySkill in enemy.enemySkill.enemySkills)
        {
            //GameObject button1 = Instantiate(button, _btnInstantiate.transform);
            //EnemySkillDescriptionBTN enemySkillDescription = button1.GetComponent<EnemySkillDescriptionBTN>();
            //enemySkillDescription.PutSkillSO(enemySkill);
            //Button buttonUI = button1.GetComponent<Button>();
            //buttonUI.onClick.AddListener(() => BtnClick(enemySkill));
            skillSO = enemySkill;
        }
    }

    public void BtnClick(EnemySkillSO enemySO)
    {
        enemySkillTxt.text = $"{enemySO.skillDescription}";
    }

    private void Update()
    {
        if(skillSO != null)
        BtnClick(skillSO);
    }
}
