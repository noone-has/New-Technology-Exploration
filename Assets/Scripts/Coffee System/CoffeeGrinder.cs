
using System.Collections.Generic;
using TMPro;
using Unity.VRTemplate;
using UnityEngine;
using UnityEngine.UI;

public class CoffeeGrinder : MonoBehaviour
{
    [SerializeField] private GrindType _targetGrindType;
    [SerializeField] private RectTransform _targetIndicator;
    [SerializeField] private Slider _groundnessDisplay;
    [SerializeField] private TMP_Text _scoreText;
    
    [Tooltip("The object that will be spawned once we are done grinding")]
    [SerializeField] private GameObject _groundCoffeePrefab;

    [SerializeField] private XRKnob _grindHandle;

    [SerializeField] private List<GrindType> _grindTypes;

    private float _currentGroundness = 0f;
    private float _lastHandleValue;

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

        Vector3 targetPosition = _targetIndicator.localPosition;
        targetPosition.x = 100*_targetGrindType.groundness-50; //magic numbers, todo make this less fragile.
        _targetIndicator.localPosition = targetPosition;

        _lastHandleValue = _grindHandle.value;
    }

    public void SetGrindType(GrindType grindType)
    {
        _targetGrindType = grindType;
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

        if(_groundnessDisplay != null)
            _groundnessDisplay.value = _currentGroundness;
    }

    /*
    private Dictionary<GrindType, float> GetCloseness()
    {
        Dictionary<GrindType, float> closenessDict = new();
        foreach(GrindType grindType in _grindTypes)
        {
            float distance = Mathf.Abs(grindType.groundness-_currentGroundness);
            closenessDict.Add(grindType, distance);
            Logger.LogDebug($"{grindType.size}: {distance}");
        }

        return closenessDict;
    }*/

    private float GetQuality()
    {
        float distance = Mathf.Abs(_targetGrindType.groundness-_currentGroundness);
        float quality = 1-distance;
        return quality;
    }

    public void EndGrind()
    {
        Vector3 spawnLocation = transform.position;
        spawnLocation -= transform.forward * 0.25f;
        GameObject portafilter = Instantiate(_groundCoffeePrefab, spawnLocation, Random.rotation);

        float quality = GetQuality();
        portafilter.GetComponent<Portafilter>().groundBeans = new GroundBeans(quality);
        _scoreText.text = $"Bean Quality: {quality}.\nTarget was {_targetGrindType.groundness} and you got {_currentGroundness}.";
        
        Logger.LogInfo(_scoreText.text, transform);
    }
}
