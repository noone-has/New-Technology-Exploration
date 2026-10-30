using UnityEngine;

public class CoffeeLiquid : Liquid
{

    [SerializeField] private CoffeeStrenghtUI _coffeeStrenghtUI;
    public CoffeeStrenghtUI CoffeeStrenghtUI => _coffeeStrenghtUI;

    /*
    [SerializeField] private LayerMask _sippingLayerMask;
    [SerializeField] private float _sippingPositionDetectRange = 0.5f;

    protected override void OnFluidDecrease()
    {
        _currentFill -= _spillSpeed * Time.deltaTime;
        if(_currentFill <= _zeroSnapValue) _currentFill = 0f;

        if(Physics.CheckSphere(transform.position, _sippingPositionDetectRange, _sippingLayerMask))
        {
            Logger.LogInfo($"Detected sipping collider", transform);
        }
    }*/
}
