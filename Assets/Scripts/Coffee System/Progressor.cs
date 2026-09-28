using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Progressor : MonoBehaviour
{
    [Tooltip("The value property of this Slider will get set to whatever the progress is. You don't have to set this.")]
    [SerializeField] private Slider _progressDisplay;

    private bool _hasDisplay = false;
    private float _progress = 0f;
    private bool _isProgressing = false;

    private protected float _duration;

    public UnityEvent onFinished = new();

    void Start()
    {
        if (_progressDisplay != null)
        {
            _hasDisplay = true;
            _progressDisplay.value = 0f;
        }
    }

    void Update()
    {
        if (_isProgressing)
        {
            _progress += 1f/_duration*Time.deltaTime;

            if (_hasDisplay)
            {
               _progressDisplay.value = _progress; 
            }

            if(_progress >= 1f)
            {
                _isProgressing = false;
                onFinished?.Invoke();
            }
        }
    }

    public void StartProgress(float duration)
    {
        _duration = duration;
        _progress = 0f;
        SetIsProgressing(true);
    }

    public void SetIsProgressing(bool enable)
    {
        _isProgressing = enable;
    }
}
