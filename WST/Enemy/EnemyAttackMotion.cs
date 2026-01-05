using DG.Tweening;
using System;
using UnityEngine;

public class EnemyAttackMotion : MonoBehaviour
{
    [Header("Size")]
    [SerializeField] private float sizeUp;
    [SerializeField] private float sizeUpDuration;
    [Header("Trans")]
    [SerializeField] private float moveTargetTransDuration;
    [SerializeField] private float moveFirstTransDuration;

    [Header("움직일 얘")]
    [SerializeField] private GameObject moveUI;

    private Transform targetPos;

    private Vector3 firstPosition;

    public Action<float> OnAttackImpact;
    public Action<bool> OnTurnEndAction;
    public Action OnStartDotWeen;
    public Action OnEndDotWeen;

    private float enemyDamage;

    private void Awake()
    {
        firstPosition = moveUI.transform.position;
    }
    public void AttackMotion()
    {
        UIButtonActionBus.Start();
        OnStartDotWeen?.Invoke();
        #region dotweenMove
        Sequence tween = DOTween.Sequence();
        tween.AppendInterval(1.5f);
        tween.Append(moveUI.transform.DOScale(1 + sizeUp, sizeUpDuration));
        tween.Append(moveUI.transform.DOMove(targetPos.position, moveTargetTransDuration));
        tween.AppendCallback(() =>
        {
            float totalDamage = enemyDamage;
            foreach (ItemSO item in ItemInventory.Instance.itemInventory)
            {
                if (item.ability == AbilityType.ProtectDamage)
                    totalDamage *= 1f - (item.itemPercent / 100f);
            }

            if (totalDamage < 0f)
                totalDamage = 0f;

            OnAttackImpact?.Invoke(totalDamage);
        });
        tween.AppendCallback(() => PlayerHitMotion.Instance.PlayHitFlash());
        tween.Append(moveUI.transform.DOMove(firstPosition, moveFirstTransDuration));
        tween.Append(moveUI.transform.DOScale(new Vector3(1, 1, 1), sizeUpDuration));
        #endregion
        tween.OnComplete(() =>            // 두트윈이 끝난거 알려주는거임 
        {
            OnEndDotWeen?.Invoke();
            CardAttack.Instance.OnTurnEnd();
            OnTurnEndAction?.Invoke(false);
            UIButtonActionBus.End();
        });
    }

    public void TargetPosSetting(Transform targetPosition)
    {
        targetPos = targetPosition;
    }

    public void EnemyDamageSetting(float damage)
    {
        enemyDamage = damage;
    }
}
