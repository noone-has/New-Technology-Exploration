using UnityEngine;

public class DrinkingScorer : MonoBehaviour
{
    [SerializeField] private string _coffeeCupTag;
    [SerializeField] private float _maxDrinkSpeed;
    [Tooltip("Time buffer after the cup stops draining after which it actually counts as the end of a sip.")]
    [SerializeField] private float _sipTimeout = 1.5f;

    private CoffeeLiquid _coffeeLiquid;

    private bool _isSipping;
    private bool _isSipBeingStopped;
    private float _sipStartTimeStamp;
    private float _sipStopTimeStamp;

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        if(_coffeeLiquid != null)
        {
            SipLogic();
        }
    }

    void SipLogic()
    {
        //Logger.LogDebug($"Is draining: {_coffeeLiquid.liquidSurfaceYDelta > 0}");
        if(_coffeeLiquid.liquidSurfaceYDelta > 0) //we are drinking
        {
            _isSipBeingStopped = false;
            if(!_isSipping) //if _isSipping is false this frame we just started sipping.
            {
                _isSipping = true;
                _sipStartTimeStamp = Time.time;
                Logger.LogInfo($"Sip started at: {_sipStartTimeStamp}.", transform);
            }
            
            if(Mathf.Abs(_coffeeLiquid.liquidSurfaceYDelta) > _maxDrinkSpeed)
            {
                Logger.LogInfo("Sipped too fast! Sip cancelled.", transform);
            }
        }
        else if(_isSipping && _coffeeLiquid.liquidSurfaceYDelta <= 0)
        {
            if (!_isSipBeingStopped)
            {
                _isSipBeingStopped = true;
                _sipStopTimeStamp = Time.time;
            }
            else
            {
                if(Time.time - _sipStopTimeStamp > _sipTimeout)
                {
                    Logger.LogInfo("Sip stopped.", transform);
                    _isSipping = false;
                    _isSipBeingStopped = false;
                }
            }
        }
    }

    /// <summary>
    /// OnTriggerEnter is called when the Collider other enters the trigger.
    /// </summary>
    /// <param name="other">The other Collider involved in this collision.</param>
    void OnTriggerEnter(Collider other)
    {
        if(other.tag == _coffeeCupTag)
        {
            Logger.LogInfo("Coffee cup in range of DrinkingScorer", transform);
            if(other.transform.parent.TryGetComponent<CoffeeLiquid>(out CoffeeLiquid component))
            {
                _coffeeLiquid = component;
            }
        }
    }

    /// <summary>
    /// OnTriggerExit is called when the Collider other has stopped touching the trigger.
    /// </summary>
    /// <param name="other">The other Collider involved in this collision.</param>
    void OnTriggerExit(Collider other)
    {
        if(other.tag == _coffeeCupTag)
        {
            Logger.LogInfo("Coffee cup left range of DrinkingScorer", transform);
            _coffeeLiquid = null;
        }
    }
}
