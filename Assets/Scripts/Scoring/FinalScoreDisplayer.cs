using UnityEngine;

[System.Serializable]
struct ScoreBracket
{
    [Range(0,1)] [Tooltip("Exclusive")]
    public float scoreRangeMin;
    [Range(0,1)] [Tooltip("Inclusive")]
    public float scoreRangeMax;
    public GameObject uiObject;
    /*
    public ScoreBracket(float scoreRangeMin, float scoreRangeMax, GameObject uiObject)
    {
        this.scoreRangeMin = scoreRangeMin;
        this.scoreRangeMax = scoreRangeMax;
        this.uiObject = uiObject;
    }*/
}

public class FinalScoreDisplayer : MonoBehaviour
{
    [SerializeField] private ScoreBracket[] scoreBrackets;

    void Start()
    {
        foreach(ScoreBracket scoreBracket in scoreBrackets)
        {
            scoreBracket.uiObject.SetActive(false);
        }
    }
    public void DisplayFinalScore(float finalScoreValue)
    {
        foreach(ScoreBracket scoreBracket in scoreBrackets)
        {
            if(finalScoreValue > scoreBracket.scoreRangeMin && finalScoreValue <= scoreBracket.scoreRangeMax)
            {
                scoreBracket.uiObject.SetActive(true);
            }
        }
    }
}
