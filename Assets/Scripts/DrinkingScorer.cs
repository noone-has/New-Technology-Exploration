using UnityEngine;

public class DrinkingScorer : MonoBehaviour
{
    [SerializeField] private string _coffeeCupTag;

    private CoffeeLiquid _coffeeLiquid;

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        if(_coffeeLiquid != null)
        {
            if(_coffeeLiquid.currentLiquidDrainAmount > 0)
                Logger.LogDebug(_coffeeLiquid.currentLiquidDrainAmount.ToString());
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
            Logger.LogDebug("COFFEE CUP IN RANGE");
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
            _coffeeLiquid = null;
        }
    }
}
