using TMPro;
using UnityEngine;

public class EnemySkillDescriptionBTN : MonoBehaviour
{
    private EnemySkillSO skillSO;
    private TextMeshProUGUI text;
    private void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void PutSkillSO(EnemySkillSO enemySkillSO)
    {
        skillSO = enemySkillSO;
    }

    private void Update()
    {
        if (skillSO != null)
            text.text = $"{skillSO.title}";
    }
}
