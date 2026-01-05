using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EnemyDeadMotion : MonoSingleton<EnemyDeadMotion>
{
    [Header("��ƼŬ ����")]
    [SerializeField] private Transform soulParticle; // ������ ��ƼŬ
    [SerializeField] private float moveDistanceX = 0.5f; // �¿� ����
    [SerializeField] private float moveUpDistance = 2f; // ���� �ö󰡴� �Ÿ�
    [SerializeField] private float moveDuration = 1.5f; // �̵� �ð�
    [SerializeField] private ParticleSystem[] particleSystems;

    [Header("����ó��")]
    [SerializeField] private Volume volume;
    private ColorAdjustments colorAdjustments;

    [Header("Sound")]
    [SerializeField] private SoundDataSO boom1;
    [SerializeField] private SoundDataSO boom2;
    [SerializeField] private SoundDataSO boom3;



    protected override void Awake()
    {
        particleSystems[0].Stop();
        particleSystems[1].Stop();
        if (volume.profile.TryGet(out colorAdjustments))
        {
            Debug.Log("ColorAdjustments ���� �Ϸ�!");
        }
        else
        {
            Debug.Log("���� �ȵ�");
        }
        //colorAdjustments.active = false;

    }
    public void EnemyDeadDotween()
    {
        Sequence seq = DOTween.Sequence();

        Vector3 startPos = soulParticle.position;
        Vector3 endPos = startPos + Vector3.up * moveUpDistance;
        seq.AppendCallback(() => particleSystems[0].Play());
        seq.JoinCallback(() => SoundManager.Instance.PlaySound(boom1));
        seq.Append(
            DOTween.To(
                () => 0f,
                t =>
                {
                    float xOffset = Mathf.Sin(t * Mathf.PI * 4f) * moveDistanceX;
                    soulParticle.position = new Vector3(startPos.x + xOffset, Mathf.Lerp(startPos.y, endPos.y, t), startPos.z);
                },
                1f,
                moveDuration
            )
        );
        seq.AppendCallback(() => particleSystems[0].Stop());
        seq.JoinCallback(() => SoundManager.Instance.PlaySound(boom2));
        seq.AppendCallback(() => particleSystems[2].Play());
        seq.AppendCallback(() => particleSystems[3].Play());
        seq.AppendInterval(0.75f);
        seq.AppendCallback(() => particleSystems[1].Play());
        seq.AppendCallback(() => ShakeCameraDOTween.Instance.Shake_EnemyDie());
        seq.AppendCallback(() =>
        {
            colorAdjustments.active = true;
            colorAdjustments.postExposure.value = -5f;
            colorAdjustments.contrast.value = 100;
            colorAdjustments.saturation.value = -100;
        })
        .AppendInterval(0.1f)
        .AppendCallback(() =>
        {
            colorAdjustments.active = false;
        });
        //seq.AppendCallback(() => particleSystems[1].Stop());
        seq.AppendInterval(0.5f);
        seq.AppendCallback(() => GameClearUI.Instance.SetBlock(true));
        seq.JoinCallback(() =>
        {
            GameClearUI.Instance.SetVisible(true);

            foreach (ItemSO item in ItemInventory.Instance.itemInventory)
            { 
                if (item.ability == AbilityType.PlyaerRecoveryInEnd)
                    PlayerHP.Instance.OnHeal(item.itemPercent);
                if (item.ability == AbilityType.GetGold)
                    MoneyManager.Instance.MoneyPlus(item.itemPercent);
            }
        });
        seq.AppendCallback(() => StartCoroutine(TimeScale0()));
    }

    private IEnumerator TimeScale0()
    {
        yield return new WaitForSeconds(0.5f);
        Time.timeScale = 0f;
    }
}
