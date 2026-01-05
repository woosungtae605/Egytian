using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class StartUICardPointer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public UnityEvent OnintEnterEvent;
    public UnityEvent OnintExitEvent;
    public void OnPointerEnter(PointerEventData eventData)
    {
        OnintEnterEvent?.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnintExitEvent?.Invoke();
    }
}
