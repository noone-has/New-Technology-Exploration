using System.Collections;
using UnityEngine;

public class CoffeeStrenghtUI : MonoBehaviour
{
    [SerializeField] private ScoreBracket[] _coffeeStrenghtBrackets;

    void Start()
    {
        HideStrenght();
    }

    public void ShowStrenghtFor(float seconds)
    {
        StartCoroutine(IEShowStrenghtFor(seconds));
    }

    IEnumerator IEShowStrenghtFor(float seconds)
    {
        ShowStrenght();

        yield return new WaitForSeconds(seconds);

        HideStrenght();
    }

    public void ShowStrenght()
    {
        float strenght = (Score.instance.ScoreValue+1)/2;
        Logger.LogInfo($"Coffee strenght: {strenght}", transform);
        foreach(ScoreBracket bracket in _coffeeStrenghtBrackets)
        {
            if(strenght > bracket.scoreRangeMin && strenght <= bracket.scoreRangeMax)
            {
                bracket.uiObject.SetActive(true);
            }
            else
            {
                bracket.uiObject.SetActive(false);
            }
        }   
    }

    public void HideStrenght()
    {
        foreach(ScoreBracket bracket in _coffeeStrenghtBrackets)
        {
            bracket.uiObject.SetActive(false);
        }
    }
}
