using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class StartUICard : MonoBehaviour
{
    [SerializeField] private RectTransform[] cards;

    [Header("CardMove")]
    [SerializeField] private float cardXMoveDistance;
    [SerializeField] private float cardYMoveDistance;
    [SerializeField] private float rotate;
    [SerializeField] private Vector2 firstPosition;

    [SerializeField] private SoundDataSO soundData;

    [Header("Dotween Move")]
    [SerializeField] private float dotweenMoveTime;

    private bool dotween;
    public int current { get; private set; }
    private void Awake()
    {
        current = 1;
        CardMover(0);
        dotween = true;
    }

    public void CardMover(int a)
    {
        if(current == a)
        {
            if(cards[current].TryGetComponent<IClickCard>(out IClickCard clickCard))
            {
                clickCard.OnClick();
            }
            return;
        }
        current = a;
        for(int i = 0; i < cards.Length; i++)
        {
            int delta = i - a;
            Vector2 position = new Vector2(delta * cardXMoveDistance, -Mathf.Abs(delta * cardYMoveDistance));
            if(i != a)
            {
                if(dotween)
                {
                    cards[i].DOAnchorPos(firstPosition + position, dotweenMoveTime);
                }
                else
                {
                    cards[i].anchoredPosition = firstPosition + position;
                }
                Canvas canvas = cards[i].GetComponent<Canvas>();
                canvas.sortingOrder = -Mathf.Abs(i-a);
                cards[i].transform.rotation = Quaternion.Euler(0, 0, rotate * (a - i));
            }
            else
            {
                if(dotween)
                {
                    cards[i].DOAnchorPos(firstPosition , dotweenMoveTime);
                }
                else
                {
                    cards[i].anchoredPosition = firstPosition;
                }
                Canvas canvas = cards[i].GetComponent<Canvas>();
                canvas.sortingOrder = 0;
                cards[i].transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
        SoundManager.Instance.PlaySound(soundData);
    }
}
