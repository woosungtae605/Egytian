using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class BenuVisual : MonoBehaviour
{
    [Header("setting")]
    [SerializeField] private float duration;
    [SerializeField] private float fadeTime;

    [SerializeField] private TextMeshProUGUI benuSkillTxt;

    private Enemy enemy;

    public void Initialize(Enemy enemy)
    {
        this.enemy = enemy;
        benuSkillTxt.gameObject.SetActive(false);
    }

    public void BenuSkillTxtHeal()
    {
        StartCoroutine(BenuSkillTxtHealCoroutine());
    }

    private IEnumerator BenuSkillTxtHealCoroutine()
    {
        benuSkillTxt.gameObject.SetActive(true);
        benuSkillTxt.text = "0";
        benuSkillTxt.alpha = 1;

        int targetHp = (int)enemy.enemySO.Hp;
        float elapsed = 0f;


        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            int current = Mathf.RoundToInt(Mathf.Lerp(0, targetHp, t));
            benuSkillTxt.text = "+ " + current.ToString();

            yield return null;
        }

        benuSkillTxt.DOFade(0, fadeTime).OnComplete(() => benuSkillTxt.gameObject.SetActive(false));
    }
}
