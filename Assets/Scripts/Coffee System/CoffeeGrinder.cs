using System.Collections.Generic;
using TMPro;
using Unity.VRTemplate;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class CoffeeGrinder : MonoBehaviour
{
    [SerializeField] private Slider _groundnessDisplay;
    [SerializeField] private TMP_Text _scoreText;
    
    [SerializeField] private XRKnob _grindHandle;

    [SerializeField] private InfoUI _infoUI;

    [SerializeField] private ScoreBracket[] _coffeeStrenghtBrackets;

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
    }

    void ShowStrenghtUI()
    {
        float strenght = (Score.instance.ScoreValue+1)/2;
        Logger.LogInfo($"Coffee strenght: {strenght}", transform);
        foreach(ScoreBracket bracket in _coffeeStrenghtBrackets)
        {
            if(strenght > bracket.scoreRangeMin && strenght <= bracket.scoreRangeMax)
            {
                bracket.uiObject.SetActive(true);
            }
            else
            {
                bracket.uiObject.SetActive(false);
            }
        }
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
        _scoreText.text = $"Bean groundness: {_currentGroundness}";
        
        float scoreAdjustValue = _currentGroundness * 2 - 1;
        Score.instance.AdjustScoreValue(scoreAdjustValue);

        Logger.LogInfo(_scoreText.text, transform);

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
            ShowStrenghtUI();
        }
    }

    public void OnObjectRemoved(SelectExitEventArgs args)
    {
        //if there is a protafilter component attached to the object that was just inserted:
        if(args.interactableObject.transform.TryGetComponent<Portafilter>(out Portafilter portafilter))
        {
            _portafilter = null;
            if(!_done) EndGrind();
        }
    }
    void Update()
    {
        //Reads the absolute rotation around the Y-axis (values will reset between 0 and 360)
        float currentYRotation = transform.localEulerAngles.y;
        
        //Logger.LogDebug("Current Y Rotation: " + currentYRotation);
    }
}
