using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public static Score instance;

    private float _score;
    public float ScoreValue => _score;

    [SerializeField] private int _stationsAmount = 2;

    void Start()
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

        _score = Random.Range(-0.6f,0.6f);

        Logger.LogInfo($"Starting Score: {_score}", transform);
    }

    /// <summary>
    /// Adjust the score value
    /// </summary>
    /// <param name="delta"></param>
    /// <returns>The new score.</returns>
    public float AdjustScoreValue(float delta)
    {
        delta/=_stationsAmount;
        _score += delta;
        Logger.LogInfo($"Score changed by: {delta*_stationsAmount}. After scaling: {delta}. New Score {_score}", "Score.cs");
        return _score;
    }
}
