using System.Collections;
using Unity.VRTemplate;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class CoffeeGrinder : MonoBehaviour
{
    [SerializeField] private Slider _groundnessDisplay;
    
    [SerializeField] private XRKnob _grindHandle;
    [SerializeField] private XRSocketInteractor _portafilterSocket;

    [SerializeField] private InfoUI _infoUI;

    [SerializeField] private float _coffeeStrenghtHideDelay = 5f;

    private Portafilter _portafilter;
    private float _currentGroundness = 0f;
    private float _lastHandleValue;
    private bool _done = false;

    void Start()
    {
        if (_grindHandle == null)
        {
            Logger.LogWarning("Grind handle (Knob) not assigned, disabling", transform);
            gameObject.SetActive(false);
            return;
        }
        if(_groundnessDisplay == null)
        {
            Logger.LogWarning("Groundness display (Slider) not assigned.", transform);
        }
        _grindHandle.onValueChange.AddListener(UpdateCurrentGroundness);

        _lastHandleValue = _grindHandle.value;

        _grindHandle.enabled = false;
    }

    private void UpdateCurrentGroundness(float newValue)
    {
        float delta = newValue-_lastHandleValue;

        //don't un-grind the beans
        if(delta < 0f)
        {
            _lastHandleValue = newValue;
            return;
        }

        _currentGroundness = Mathf.Clamp01(_currentGroundness+delta);

        _lastHandleValue = newValue;

        if(_portafilter != null)
        {
            _portafilter.SetFilledValue(1f);
        }
        
        if(_groundnessDisplay != null)
            _groundnessDisplay.value = _currentGroundness;
    }

    public void EndGrind()
    {
        float scoreAdjustValue = _currentGroundness * 2 - 1;
        Score.instance.AdjustScoreValue(scoreAdjustValue);

        Logger.LogInfo($"Bean groundness: {_currentGroundness}", transform);

        _infoUI.ShowDoneUI();

        _currentGroundness = 0f;

        _done = true;
    }

    public void OnObjectInserted(SelectEnterEventArgs args)
    {
        //if there is a protafilter component attached to the object that was just inserted:
        if(args.interactableObject.transform.TryGetComponent<Portafilter>(out Portafilter portafilter))
        {
            _portafilter = portafilter;
            _grindHandle.enabled = true;
        }
    }

    public void OnObjectRemoved(SelectExitEventArgs args)
    {
        //if there is a protafilter component attached to the object that was just inserted:
        if(args.interactableObject.transform.TryGetComponent<Portafilter>(out Portafilter portafilter))
        {
            _portafilter = null;
            if(!_done) {
                EndGrind();
                _grindHandle.enabled = false;
                _portafilterSocket.enabled = false;
            }
        }
    }
    void Update()
    {
        //Reads the absolute rotation around the Y-axis (values will reset between 0 and 360)
        float currentYRotation = transform.localEulerAngles.y;
        
        //Logger.LogDebug("Current Y Rotation: " + currentYRotation);
    }
}
