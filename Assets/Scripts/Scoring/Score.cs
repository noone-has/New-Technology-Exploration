using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public enum ScoringPhase
{
    Preparing,
    Drinking,
    Done
}

public class Score : MonoBehaviour
{
    public static Score instance;
    public bool isCoffeeDone;

    private float _score;
    public float ScoreValue => _score;

    private ScoringPhase _scoringPhase = ScoringPhase.Preparing;
    public ScoringPhase ScoringPhase => _scoringPhase;

    [SerializeField] private int _stationsAmount = 2;

    private List<XRGazeInterest> _gazeInterests = new();
    public List<XRGazeInterest> GazeInterests => _gazeInterests;

    [SerializeField] private List<Transform> _pointBonusTransforms;
    public List<Transform> PointBonusTransforms => _pointBonusTransforms;

    private int _totalGazePoints;
    private int _collectedGazePoints;
    [SerializeField] private Color _gazeInterestColor;

    [SerializeField] private float _maxSipPoints = 25;
    [SerializeField] private float _targetSippingPoints = 100;
    private float _collectedDrinkingPoints;

    [SerializeField] private FinalScoreDisplayer _finalScoreDisplayer;

    [SerializeField] private TMP_Text _tempScoreText;

    void Awake()
    {
        if(instance != this && instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(gameObject);
        }

        bool weak = Random.value < 0.5f;
        if (weak)
        {
            _score = Random.Range(-0.7f, -0.25f);
        }
        else
        {
            _score = Random.Range(0.25f, 0.7f);
        }

        Logger.LogInfo($"Starting Score: {_score}", transform);
    }

    void Update()
    {
        if(_tempScoreText != null)
        {
            _tempScoreText.text = $"{_score}\n{_collectedDrinkingPoints}/{_targetSippingPoints}\n{_collectedGazePoints}/{_totalGazePoints}\nPhase:{_scoringPhase}";
        }
    }

    public void SetScoringPhase(ScoringPhase newScoringPhase)
    {
        _scoringPhase = newScoringPhase;
        Logger.LogInfo($"Scoring Phase is now: {_scoringPhase}", transform);
        if(newScoringPhase == ScoringPhase.Drinking)
        {
            SetInterestOutlines(4f);
        }
    }

    void SetInterestOutlines(float width)
    {
        foreach(XRGazeInterest gazeInterest in _gazeInterests)
        {
            gazeInterest.SetOutline(width, _gazeInterestColor);
        }
    }

    /// <summary>
    /// Adjust the score value
    /// </summary>
    /// <param name="delta"></param>
    /// <returns>The new score.</returns>
    public float AdjustScoreValue(float delta)
    {
        if(_scoringPhase != ScoringPhase.Preparing) return _score;

        delta/=_stationsAmount;
        _score += delta;
        Logger.LogInfo($"Score changed by: {delta*_stationsAmount}. After scaling: {delta}. New Score {_score}", "Score.cs");
        return _score;
    }

    public void RegisterGazeInterest(XRGazeInterest gazeInterest)
    {
        _totalGazePoints += gazeInterest.Value;
        _gazeInterests.Add(gazeInterest);
    }

    public void CollectedGazeInterest(XRGazeInterest gazeInterest)
    {
        _collectedGazePoints += gazeInterest.Value;

        Logger.LogInfo($"Current Gaze Scoring: {(float)_collectedGazePoints/(float)_totalGazePoints}", transform);
    }

    public void AddSippingPoints(float multiplier)
    {
        float points = _maxSipPoints * multiplier;
        _collectedDrinkingPoints += points;
        Logger.LogInfo($"Drinking points added: {points}. Total is now {_collectedDrinkingPoints}.", transform);
    }

    public void EndGameAndDisplayScore()
    {
        _scoringPhase = ScoringPhase.Done;

        _finalScoreDisplayer.DisplayFinalScore(GetFinalScore());
    }

    float GetFinalScore()
    {
        float sippingPoints = (float)_collectedDrinkingPoints / (float)_targetSippingPoints;
        float gazingPoints = (float)_collectedGazePoints / (float)_totalGazePoints;
        float preperationPoints = 1 - Mathf.Abs(_score);
        float finalScore = (sippingPoints + gazingPoints + preperationPoints)/3;

        Logger.LogInfo($"Score calculation: {sippingPoints} + {gazingPoints} + {preperationPoints} = {finalScore}", transform);

        return finalScore;
    }
}
