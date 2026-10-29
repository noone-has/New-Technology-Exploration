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
    [SerializeField] private TMP_Text _scoreText;

    [Tooltip("Deviation in extraction time (s) that maximum strenght/weakness to be applied to the Score.")]
    [SerializeField] private float _maxDeviation = 7.5f;
    [SerializeField] InfoUI _infoUI;

    private bool _hasPortafilter = false;

    private bool _isBrewing;
    private float _extractionStartTime;
    private bool _done = false;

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
        if (_isBrewing && _cupInteractable != null)
        {
            Liquid liquid = _cupInteractable.GetComponent<Liquid>();
            liquid.EditSurfaceY(1/_targetExtractionTime*_coffeeFillSpeed*Time.deltaTime);
        }
    }

    public void SetHasPortafilter(bool enable)
    {
        _hasPortafilter = enable;
    }

    private void OnCupPlaced(SelectEnterEventArgs args)
    {
        _cupInteractable = args.interactableObject.transform.GetComponent<XRGrabInteractable>();
    }

    private void OnCupRemoved(SelectExitEventArgs args)
    {
        _cupInteractable = null;
        StopBrewing();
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
        if (_isBrewing && !_done)
        {
            _done = true;
            _isBrewing = false;
            float extractionTime = Time.time - _extractionStartTime;
            float deviationFromTarget = extractionTime - _targetExtractionTime;
            
            _scoreText.text = $"Target: {_targetExtractionTime}s, Time: {extractionTime}s\nDeviation: {deviationFromTarget}s";
            Logger.LogInfo(_scoreText.text, transform);
            _infoUI.ShowDoneUI();

            float scoreAdjustValue = Mathf.InverseLerp(-_maxDeviation, _maxDeviation, deviationFromTarget) * 2 - 1;
            Score.instance.AdjustScoreValue(scoreAdjustValue);
            Score.instance.isCoffeeDone = true;
        }
    }
}
