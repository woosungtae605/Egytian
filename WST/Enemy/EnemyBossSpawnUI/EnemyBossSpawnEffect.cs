using System.Collections;
using DG.Tweening;
using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBossSpawnEffect : MonoBehaviour
{
    [Header("Àû¿ë")]
    [SerializeField] private float spawnTiming;
    [SerializeField] private float goTime;
    [SerializeField] private float stayTime;
    [SerializeField] private GameObject AppearGameObj;

    [SerializeField] private TextMeshProUGUI text1;
    [SerializeField] private TextMeshProUGUI text2;
    [SerializeField] private RectTransform rect;

    private Image spriteRenderer;
    private Material mat;

    private void Awake()
    {
        spriteRenderer = GetComponent<Image>();
        mat = spriteRenderer.material;
    }
    private void Start()
    {
        StartCoroutine(SpawnEffect());
        text1.gameObject.SetActive(true);
        text2.gameObject.SetActive(true);
    }

    IEnumerator SpawnEffect()
    {
        mat.SetVector("_BossView", new Vector2(1, 0));

        yield return new WaitForSeconds(spawnTiming);

        Sequence seq = DOTween.Sequence();

        seq.Append(mat.DOVector(new Vector4(0, 0, 0, 0), "_BossView", goTime).SetEase(Ease.Linear));
        yield return new WaitForSeconds(0.3f);
        seq.Join(text1.transform.DOMoveX(rect.anchoredPosition.x,goTime));
        seq.Join(text2.transform.DOMoveX(rect.anchoredPosition.x, goTime));
        seq.Join(text1.DOFade(1, goTime));
        seq.Join(text2.DOFade(1, goTime));

        yield return new WaitForSeconds(goTime + stayTime);

        Sequence seq2 = DOTween.Sequence();

        seq2.Append(mat.DOVector(new Vector4(-1, 0, 0, 0), "_BossView", goTime).SetEase(Ease.Linear));
        yield return new WaitForSeconds(0.1f);
        seq2.Join(text1.transform.DOMoveX(rect.anchoredPosition.x + 1, goTime));
        seq2.Join(text2.transform.DOMoveX(rect.anchoredPosition.x + 1, goTime));
        seq.Join(text1.DOFade(0, goTime/2));
        seq.Join(text2.DOFade(0, goTime/2));

        yield return new WaitForSeconds(goTime);

        AppearGameObj.SetActive(false);
    }
}
