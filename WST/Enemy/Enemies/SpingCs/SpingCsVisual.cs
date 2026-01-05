using DG.Tweening;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpingCsVisual : MonoBehaviour
{
    [Header("SpingCs")]
    [SerializeField] private TextMeshProUGUI spingCsText;
    [SerializeField] private Button Obtn;
    [SerializeField] private Button Xbtn;
    [SerializeField] private SpingCsQestionSO[] spingCsQestionSOs;
    [SerializeField] private TextMeshProUGUI skillTxt;

    [Header("Dotween")]
    [SerializeField] private float doFadeTime;
    [SerializeField] private float doMoveTime;
    [SerializeField] private float doMoveDistance;

    private Vector3 skillTxtOriginPos;

    private bool answer;

    [SerializeField] private float saySpeed;

    private Enemy enemy;

    private void Start()
    {
        skillTxtOriginPos = skillTxt.rectTransform.position;
    }

    public void Initialize(Enemy enemy)
    {
        this.enemy = enemy;
    }

    [ContextMenu("스킬")]
    public void EnemySkill()
    {
        int rand = Random.Range(0, spingCsQestionSOs.Length);
        answer = spingCsQestionSOs[rand].result;
        StartCoroutine(SpingCsSkill(spingCsQestionSOs[rand].qestion));
    }

    IEnumerator SPingCsSay(string say)
    {
        spingCsText.text = "";
        StringBuilder sb = new();
        for (int i = 0; i < say.Length; i++)
        {
            sb.Append(say[i]);
            spingCsText.text = $"{sb}";
            yield return new WaitForSeconds(saySpeed);
        }
    }

    IEnumerator SpingCsSkill(string say)
    {
        yield return StartCoroutine(SPingCsSay(say));
        BTNSetActive(true);
    }

    IEnumerator SpingCsLastSay(string say)
    {
        yield return StartCoroutine(SPingCsSay(say));
        yield return new WaitForSeconds(1);
        spingCsText.text = "";
    }

    public void PanaltyOrReWard(bool value)
    {
        BTNSetActive(false);
        enemy.TurnEndAction?.Invoke(false);

        bool val = value;
        if (val == answer)
        {
            Reward();
            StartCoroutine(SpingCsLastSay("정답"));
        }
        else
        {
            Panalty();
            StartCoroutine(SpingCsLastSay("오답"));
        }
    }

    public void BTNSetActive(bool value)
    {
        Obtn.gameObject.SetActive(value);
        Xbtn.gameObject.SetActive(value);
    }

    private void Reward()
    {
        int rand = Random.Range(0, 4);
        Debug.Log("작동됨11");
        switch (rand)
        {
            case 0:
                enemy.Status.UpgradeTurn(1, UpgradeType.plus);
                StartCoroutine(ShowEffectText("적 턴 +1", Color.green));
                break;
            case 1:
                PlayerHP.Instance.OnHeal(10);
                StartCoroutine(ShowEffectText("플레이어 HP +10", Color.green));
                break;
            case 2:
                enemy.Status.UpgradeAttack(-20, UpgradeType.plus);
                StartCoroutine(ShowEffectText("적 공격력 -20", Color.green));
                break;
            case 3:
                enemy.Status.UpgradeHp(-100, UpgradeType.plus);
                StartCoroutine(ShowEffectText("적 체력 -100", Color.green));
                break;
        }
    }

    private void Panalty()
    {
        int rand = Random.Range(0, 4);
        Debug.Log("작동됨22");
        switch (rand)
        {
            case 0:
                enemy.Status.UpgradeTurn(-1, UpgradeType.plus);
                StartCoroutine(ShowEffectText("적 턴 -1", Color.red));
                break;
            case 1:
                PlayerHP.Instance.OnTakeDamage(10);
                StartCoroutine(ShowEffectText("플레이어 HP -10", Color.red));
                break;
            case 2:
                enemy.Status.UpgradeAttack(20, UpgradeType.plus);
                StartCoroutine(ShowEffectText("에너미 공격력 +20", Color.red));
                break;
            case 3:
                enemy.Status.UpgradeHp(100, UpgradeType.plus);
                StartCoroutine(ShowEffectText("에너미 체력 +100", Color.red));
                break;
        }
    }

    private IEnumerator ShowEffectText(string txt, Color color)
    {
        if(skillTxt == null)
        {
            Debug.LogError("스킬텍스트 직렬화 안해줌");
            yield break;
        }
        // 기본 설정
        skillTxt.text = txt;
        skillTxt.color = color;
        skillTxt.alpha = 0;
        skillTxt.rectTransform.position = skillTxtOriginPos;

        //움직임
        Sequence sequence = DOTween.Sequence();
        sequence.Append(skillTxt.DOFade(1, doFadeTime));
        sequence.Join(skillTxt.transform.DOMoveY(skillTxtOriginPos.y + doMoveDistance, doMoveTime));
        sequence.Append(skillTxt.DOFade(0, doFadeTime));

        yield return sequence.WaitForCompletion();

        //뒷처리
        skillTxt.transform.position = skillTxtOriginPos;
        skillTxt.text = "";
    }
}
