using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class UIInteractionToggle : MonoBehaviour
{
    private int _pointersInside;
    private CanvasGroup _canvasGroup;

    void Start()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    void Update()
    {
        if(_pointersInside == 0 && Input.anyKeyDown)
        {
            ToggleInteraction(false);
        }
    }

    public void ToggleInteraction(bool enabled)
    {
        _canvasGroup.blocksRaycasts = enabled;
        _canvasGroup.interactable = enabled;
    }

    public void AddPointerInside()
    {
        _pointersInside++;
        Logger.LogDebug($"Pointers inside: {_pointersInside}");
    }

    public void RemovePointerInside()
    {
        _pointersInside--;
        Logger.LogDebug($"Pointers inside: {_pointersInside}");
    }
}
