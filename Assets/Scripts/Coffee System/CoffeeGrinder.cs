
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Progressor))]
public class CoffeeGrinder : MonoBehaviour
{
    [SerializeField] private GrindType _grindType;
    
    [Tooltip("The object that will be spawned once we are done grinding")]
    [SerializeField] private GameObject _groundCoffeePrefab;

    private Progressor _progressor;

    void Start()
    {
        _progressor = GetComponent<Progressor>();
        _progressor.onFinished.AddListener(DoneGrinding);
    }

    private void DoneGrinding()
    {
        Logger.LogInfo("Done.", transform);
        Vector3 spawnLocation = transform.position;
        spawnLocation -= transform.forward * 0.25f;
        Instantiate(_groundCoffeePrefab, spawnLocation, Random.rotation);
    }

    public void SetGrindType(GrindType grindType)
    {
        _grindType = grindType;
    }

    public void StartGrind()
    {
        Logger.LogInfo($"Grinding: {_grindType.size}", transform);
        _progressor.StartProgress(_grindType.duration);
    }
}
