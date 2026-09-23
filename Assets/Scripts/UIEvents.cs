using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.Interactions;

public class UIEvents : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [Tooltip("This needs an UI component to be present on this object or it wont detect any events. (Image, Button, Selectable)")]
    [SerializeField] private bool READMYTOOLTIP;
    [SerializeField] private UnityEvent _onPointerDown = new();
    [SerializeField] private UnityEvent _onPointerUp = new();
    [SerializeField] private UnityEvent _onPointerEnter = new();
    [SerializeField] private UnityEvent _onPointerExit = new();
    [SerializeField] private UnityEvent _onPointerMove = new();

    public void OnPointerDown(PointerEventData eventData)
    {
        _onPointerDown?.Invoke();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _onPointerEnter?.Invoke();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _onPointerExit?.Invoke();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        _onPointerMove?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _onPointerUp?.Invoke();
    }
}
