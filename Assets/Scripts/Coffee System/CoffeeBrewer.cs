using UnityEngine;
using UnityEngine.UI;

public class CoffeeBrewer : MonoBehaviour
{
    [SerializeField] private float _targetExtractionTime = 25f;

    private bool _hasCup = false;
    private bool _hasPortafilter = false;

    private bool _isBrewing;
    private float _extractionStartTime;

    void Start()
    {

    }

    public void SetHasCup(bool enable)
    {
        _hasCup = enable;
    }

    public void SetHasPortafilter(bool enable)
    {
        _hasPortafilter = enable;
    }

    public void StartBrewing()
    {
        if (_hasCup && _hasPortafilter)
        {
            Logger.LogInfo("Brewing...", transform);
            _isBrewing = true;
            _extractionStartTime = Time.time;
        }
    }

    public void StopBrewing()
    {
        if (_isBrewing)
        {
            _isBrewing = false;
            float extractionTime = Time.time - _extractionStartTime;
            float deviationFromTarget = Mathf.Abs(_targetExtractionTime-extractionTime);
            Logger.LogInfo($"Deviation from target extraction time({_targetExtractionTime}): {deviationFromTarget}", transform);
        }
    }
}
