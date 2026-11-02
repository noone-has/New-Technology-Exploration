using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class XRGazeInterest : XRBaseInteractable
{

    [Tooltip("Amount of points awarded when looked at.")]
    [SerializeField] private int _value;
    [Tooltip("Minimum time in seconds this needs to be looked at for points to be awarded.")]
    [SerializeField] private float _minimumGazeTime;

    public UnityEvent OnInterestCollected = new();

    private float _startGazeTimeStamp;
    private bool _isGazedAt = false;
    private bool _isCollected = false;

    private Score _score;

    private Outline[] _outlines;

    public int Value => _value;

    protected override void Awake()
    {
        base.Awake();
        base.allowGazeInteraction = true;
    }

    void Start()
    {
        _outlines = GetComponentsInChildren<Outline>();
        SetOutline(0f, Color.white);

        _score = FindFirstObjectByType<Score>();
        if(_score == null)
        {
            Logger.LogWarning("Couldn't find Score object. Disabling.", transform);
            gameObject.SetActive(false);
            enabled = false;
        }

        _score.RegisterGazeInterest(this);
    }

    void Update()
    {
        float timeGazed = Time.time - _startGazeTimeStamp;
        if(timeGazed > _minimumGazeTime && _isGazedAt && !_isCollected && Score.instance.ScoringPhase == ScoringPhase.Drinking)
        {
            Logger.LogInfo($"Looked at {transform} for {timeGazed} seconds and earned {_value} points!", transform);
            OnCollected();
        }
    }

    public void SetOutline(float width, Color color)
    {
        foreach(Outline outline in _outlines)
        {
            outline.OutlineWidth = width;
            outline.OutlineColor = color;
            outline.OutlineMode = Outline.Mode.OutlineAll;   
        }
    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        Logger.LogInfo("Gazing started.", transform);
        OnStartGaze();
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
        Logger.LogInfo("Gazing ended.", transform);
        OnEndGaze();
    }

    protected void OnStartGaze()
    {
        _startGazeTimeStamp = Time.time;
        _isGazedAt = true;
    }

    protected void OnEndGaze()
    {
        _isGazedAt = false;
    }

    protected void OnCollected()
    {
        _isCollected = true;
        _score.CollectedGazeInterest(this);
        SetOutline(0f, Color.white);
        OnInterestCollected?.Invoke();
    }
}