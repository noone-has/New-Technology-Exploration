using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class CoffeeBrewer : MonoBehaviour
{
    [SerializeField] private XRSocketInteractor _cupSocket;
    [SerializeField] private float _targetExtractionTime = 25f;
    [SerializeField] private float _coffeeFillSpeed;

    [Tooltip("Deviation in extraction time (s) that maximum strenght/weakness to be applied to the Score.")]
    [SerializeField] private float _maxDeviation = 7.5f;
    [SerializeField] private AudioSource _machineSound;
    [SerializeField] private AudioSource _pourSound;
    [SerializeField] private float _fadeSpeed = 0.2f;
    
    [SerializeField] InfoUI _infoUI;
    [SerializeField] CoffeeStrenghtUI _coffeeStrenghtUI;

    private bool _hasPortafilter = false;
    private bool _isExtracting;
    private bool _isPouring;
    private float _extractionStartTime;
    private bool _done = false;
    private bool _doneExtracting;

    private Liquid _coffeeLiquid;

    private XRGrabInteractable _cupInteractable;

    void Start()
    {
        if(_cupSocket == null)
        {
            Logger.LogWarning("No socket assigned, disabling.", transform);
            this.enabled = false;
            gameObject.SetActive(false);
            return;
        }

        _cupSocket.selectEntered.AddListener(OnCupPlaced);
        _cupSocket.selectExited.AddListener(OnCupRemoved);
    }

    void Update()
    {
        if (_isExtracting)
        {
            _machineSound.volume = Mathf.MoveTowards(
                _machineSound.volume, 0.1f, _fadeSpeed * Time.deltaTime);
        }

        if (_isPouring && _cupInteractable != null)
        {
            _coffeeLiquid.EditSurfaceY(1 / _targetExtractionTime * _coffeeFillSpeed * Time.deltaTime);
        }
    }

    public void SetHasPortafilter(bool enable)
    {
        _hasPortafilter = enable;
        if(enable == true)
        {
            _coffeeStrenghtUI.ShowAndHideStrenght();
        }
    }

    private void OnCupPlaced(SelectEnterEventArgs args)
    {
        _cupInteractable = args.interactableObject.transform.GetComponent<XRGrabInteractable>();
        _coffeeLiquid = _cupInteractable.GetComponent<CoffeeLiquid>();

        if(_doneExtracting && !_isPouring)
        {
            _isPouring = true;
        }
    }

    private void OnCupRemoved(SelectExitEventArgs args)
    {
        _cupInteractable = null;

        if(!_isPouring) return;

        _isPouring = false;

        _machineSound.Stop();
        _pourSound.Stop();

        if(_doneExtracting){
            _infoUI.ShowDoneUI();
            Score.instance.SetScoringPhase(ScoringPhase.Drinking);
        }
    }

    public void StartExtracting()
    {
        if (_hasPortafilter && !_isExtracting && !_isPouring && !_done)
        {
            _isExtracting = true;

            _extractionStartTime = Time.time;

            _machineSound.volume = 0f;
            _machineSound.Play();

            Logger.LogInfo("extracting", transform);
        }
    }

    public void StopExtracting()
    {
        if (_isExtracting && !_done)
        {
            _machineSound.Stop();
         
            _done = true;
 
            float extractionTime = Time.time - _extractionStartTime;
            float deviationFromTarget = extractionTime - _targetExtractionTime;
            
            Logger.LogInfo($"Target: {_targetExtractionTime}s, Time: {extractionTime}s\nDeviation: {deviationFromTarget}s", transform);

            float scoreAdjustValue = Mathf.InverseLerp(-_maxDeviation, _maxDeviation, deviationFromTarget) * 2 - 1;
            
            Score.instance.AdjustScoreValue(scoreAdjustValue);
            Score.instance.isCoffeeDone = true;
            
            _doneExtracting = true;
            _isExtracting = false;

            if(_cupInteractable != null)
                _isPouring = true;

            _pourSound.Play();
        }
    }
}
