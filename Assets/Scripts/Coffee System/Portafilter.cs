using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/*
public struct GroundBeans
{
    public readonly float quality;
    public int tamps;

    public GroundBeans(float quality)
    {
        this.quality = quality;
        this.tamps = 0;
    }
}*/

[RequireComponent(typeof(XRGrabInteractable))]
public class Portafilter : MonoBehaviour
{
    [SerializeField] private string _tamperTag = "Tamper";
    [SerializeField] private InteractionLayerMask _espressoMachineInteractionLayerMask;
    [SerializeField] private GameObject _coffeeObject;
    [SerializeField] private float _tampedScale = 0.7f;

    [SerializeField] private CoffeeStrenghtUI _coffeeStrenghtUI;
    public CoffeeStrenghtUI CoffeeStrenghtUI => _coffeeStrenghtUI;
        
    private XRGrabInteractable _grabInteractable;

    private float _filledValue = 0f;

    void Start()
    {
        UpdateCoffeeScale();

        _grabInteractable = GetComponent<XRGrabInteractable>();
    }

    /// <summary>
    /// OnTriggerEnter is called when the Collider other enters the trigger.
    /// </summary>
    /// <param name="other">The other Collider involved in this collision.</param>
    void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == _tamperTag && _filledValue > _tampedScale)
        {
            Transform tamper = other.transform;
            float angle = Quaternion.Angle(tamper.rotation, transform.rotation);
            Logger.LogDebug(angle.ToString());
            SetFilledValue(_tampedScale);
            EnableEspressoInteraction();
            tamper.parent.GetComponent<InfoUI>().ShowDoneUI();
        }
    }

    public void SetFilledValue(float filledValue)
    {
        _filledValue = filledValue;
        UpdateCoffeeScale();
    }

    void UpdateCoffeeScale()
    {
        Vector3 currentScale = _coffeeObject.transform.localScale;
        currentScale.z = _filledValue * 100;
        _coffeeObject.transform.localScale = currentScale;
        if(_filledValue <= 0.01f)
        {
            _coffeeObject.SetActive(false);
        }
        else
        {
            _coffeeObject.SetActive(true);
        }
    }

    public void EnableEspressoInteraction()
    {
        _grabInteractable.interactionLayers = _espressoMachineInteractionLayerMask;
    }

    public void ShowStrenghtUI()
    {
        _coffeeStrenghtUI.ShowStrenghtFor(5f);
    }
}
