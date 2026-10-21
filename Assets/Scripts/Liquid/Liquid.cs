using UnityEngine;

public class Liquid : MonoBehaviour
{
    [SerializeField] private float _spillSpeed;
    [SerializeField] private float _startFillValue;
    [Tooltip("Degrees of extra tilt on top of the tilt angle that is accepted.")]
    [SerializeField] private float _spillBuffer;
    [Tooltip("Renderer of the liquid object that has the liquid shader.")]
    [SerializeField] private Renderer _liquidRenderer;
    [Tooltip("Value at which the fill value will snap down to zero.")]
    [SerializeField] private float _zeroSnapValue = 0.05f;

    private float _currentFill;
    public float currentFill
    {
        get { return _currentFill; }
        set { _currentFill = value; }
    }

    [SerializeField] private Color _liquidColor;
    public Color liquidColor
    {
        get { return _liquidColor; }
        set { _liquidColor = value; }
    }

    void Start()
    {
        _currentFill = _startFillValue;
    }

    void Update()
    {
        Spill();

        //fill value in the shader is -1 to 1
        float shaderFillValue = _currentFill*2-1;
        Logger.LogDebug($"SHADERFILLVALUE:{shaderFillValue}");
        if(shaderFillValue == -1)
        {
            shaderFillValue = -1.2f;
        }
        //shadergraph variables are referenced with a _ prefix thats just how it is.
        _liquidRenderer.material.SetFloat("_Fill", shaderFillValue);
        _liquidRenderer.material.SetColor("_SideColor", _liquidColor);
    }

    private void Spill()
    {
        float xRotation = transform.rotation.eulerAngles.x;

        float xTilt=0f;
        if(xRotation >= 270f && xRotation < 360f)
        {
            xTilt = 360-xRotation;
        }
        else if(xRotation > 0f && xRotation <= 90f)
        {
            xTilt = xRotation;
        }

        float zRotation = transform.rotation.eulerAngles.z;

        float zTilt=0f;
        if(zRotation >= 270f && zRotation < 360f)
        {
            xTilt = 360-zRotation;
        }
        else if(zRotation > 0f && zRotation <= 90f)
        {
            xTilt = zRotation;
        }

        float tilt = Mathf.Max(xTilt, zTilt);
        if(tilt <= 0) return;

        //max tilt is factor of cup "emptyness" times 90 deg (completely sideways) plus the buffer.
        float maxTilt = (1-_currentFill)*90f+_spillBuffer;

        float tiltDelta = tilt - maxTilt;

        if(tiltDelta > 0f)
        {
            _currentFill -= _spillSpeed * Time.deltaTime;
            if(_currentFill <= _zeroSnapValue) _currentFill = 0f;

            Logger.LogDebug($"SPILLING!! new fill value:{_currentFill}");
        }
    }
}
