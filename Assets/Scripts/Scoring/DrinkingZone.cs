using UnityEngine;

public class DrinkingZone : MonoBehaviour
{
    [SerializeField] private string _playerTag = "Player";

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == _playerTag && Score.instance.isCoffeeDone)
        {
            Score.instance.SetScoringPhase(ScoringPhase.Drinking);
        }
    }
}
