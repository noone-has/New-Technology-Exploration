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
    [SerializeField] private TMP_Text _scoreText;

    private bool _hasCup = false;
    private bool _hasPortafilter = false;

    private bool _isBrewing;
    private float _extractionStartTime;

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
    }

    void Update()
    {
        if (_isBrewing && _cupInteractable != null)
        {
            Liquid liquid = _cupInteractable.GetComponent<Liquid>();
            liquid.currentFill += 0.1f*Time.deltaTime;
            print(liquid.currentFill);
        }
    }

    public void SetHasPortafilter(bool enable)
    {
        _hasPortafilter = enable;
    }

    private void OnCupPlaced(SelectEnterEventArgs args)
    {
        print(args.interactableObject);
        _cupInteractable = args.interactableObject.transform.GetComponent<XRGrabInteractable>();
        print(_cupInteractable);
    }

    public void StartBrewing()
    {
        if (_cupInteractable != null && _hasPortafilter)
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
            float deviationFromTarget = _targetExtractionTime-extractionTime;
            
            _scoreText.text = $"Target: {_targetExtractionTime}s, Time: {extractionTime}s\nDeviation: {deviationFromTarget}s";
            Logger.LogInfo(_scoreText.text, transform);
        }
    }
}
