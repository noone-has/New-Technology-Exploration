using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Progressor))]
public class CoffeeBrewer : MonoBehaviour
{
    [SerializeField] private float _speed = 0.05f;

    private bool _hasCup = false;
    private bool _hasPortafilter = false;
    private Progressor _progressor;

    void Start()
    {
        _progressor = GetComponent<Progressor>();
    }

    public void SetHasCup(bool enable)
    {
        _hasCup = enable;
    }

    public void SetHasPortafilter(bool enable)
    {
        _hasPortafilter = enable;
    }

    public void StartMaking()
    {
        if (_hasCup && _hasPortafilter)
        {
            Logger.LogInfo("Brewing...", transform);
            _progressor.StartProgress(1/_speed);
        }
    }
}
