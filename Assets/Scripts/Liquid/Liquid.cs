using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

public class Liquid : MonoBehaviour
{
    [SerializeField] protected float _spillSpeed;
    [SerializeField] protected float _startFillValue;
    [Tooltip("Degrees of extra tilt on top of the tilt angle that is accepted.")]
    [SerializeField] protected float _spillBuffer;
    [Tooltip("Number of points that will be used to determine if the liquid should spill.")]
    [SerializeField] protected int _rimCheckPoints = 16;
    [Tooltip("Radius of the rim")]
    [SerializeField] protected float _rimRadius;
    [Tooltip("This transform is used for determining the height of the rim of the cup. Position it there before playing.")]
    [SerializeField] protected Transform _rimTop;
    [Tooltip("This transform is used for determining the height of the bottom of the cup. Position it there before playing.")]
    [SerializeField] protected Transform _cupBottom;
    [Tooltip("This transform is used for keeping track of the surface height of the liquid. Position it there before playing.")]
    [SerializeField] protected Transform _liquidTopTransform;
    [Tooltip("Renderer of the liquid object that has the liquid shader.")]
    [SerializeField] protected Renderer _liquidRenderer;
    [Tooltip("Value at which the fill value will snap down to zero.")]
    [SerializeField] protected float _zeroSnapValue = 0.05f;

    protected float _currentFill;
    public float currentFill
    {
        get { return _currentFill; }
        set { _currentFill = value; }
    }

    [SerializeField] protected Color _liquidColor;
    public Color liquidColor
    {
        get { return _liquidColor; }
        set { _liquidColor = value; }
    }

    protected List<Transform> _rimCheckTranforms = new();

    public float currentLiquidDrainAmount;

    void Start()
    {
        _currentFill = _startFillValue;

        //instantiate the points for checking the rim
        foreach(Vector3 spawnPos in GetRimPoints(_rimCheckPoints, _rimRadius))
        {
            GameObject newPoint = new GameObject();
            newPoint.transform.SetParent(transform);
            newPoint.transform.position = spawnPos;
            _rimCheckTranforms.Add(newPoint.transform);
        }
    }

    Vector3[] GetRimPoints(int pointNum, float radius)
    {
        Vector3[] points = new Vector3[pointNum];

        for(int i = 0; i < _rimCheckPoints; i++)
        {
            float radians = 2 * Mathf.PI / _rimCheckPoints * i;

            float vertical = Mathf.Sin(radians);
            float horizontal = Mathf.Cos(radians);

            Vector3 spawnPoint = new Vector3(horizontal, 0, vertical);
            spawnPoint *= _rimRadius;

            spawnPoint = _rimTop.position + spawnPoint;

            points[i] = spawnPoint;
        }

        return points;
    }

    Transform GetRimCheckTransform()
    {
        Transform lowestTransform = _rimCheckTranforms[0];

        foreach(Transform rimCheckTransform in _rimCheckTranforms)
        {
            if(rimCheckTransform.position.y < lowestTransform.position.y)
            {
                lowestTransform = rimCheckTransform;
            }
        }

        return lowestTransform;
    }

    void Update()
    {
        UpdateFillValue();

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
        _liquidRenderer.material.SetFloat("_SurfaceWorldY", _liquidTopTransform.position.y);
    }

    private void UpdateFillValue()
    {
        Logger.LogDebug(_liquidTopTransform.ToString());

        Transform rimCheckTransform = GetRimCheckTransform();
        float positionDelta = _liquidTopTransform.position.y - rimCheckTransform.position.y;

        if (positionDelta > 0f)
        {
            DecreaseFluid(positionDelta * _spillSpeed * Time.deltaTime);

            //update the liquid top position.
            //Vector3 liquidPositionDelta = new Vector3(0, _currentFill*0.01f, 0);
            Vector3 newLiquidPos = _liquidTopTransform.localPosition;
            newLiquidPos.y = _currentFill*0.01f;
            _liquidTopTransform.localPosition = newLiquidPos;

            Logger.LogDebug($"SPILLING!! new fill value:{_currentFill}, position delta:{positionDelta}, DECREASING BY fluid: {positionDelta * Time.deltaTime}, Decreasing liquidtoppos by:{-positionDelta * _spillSpeed * Time.deltaTime}");
        }
    }

    protected virtual void DecreaseFluid(float decreaseAmount)
    {
        _currentFill -= decreaseAmount;
        currentLiquidDrainAmount = decreaseAmount;
        if(_currentFill <= _zeroSnapValue) _currentFill = 0f;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        if(_rimCheckTranforms.Count > 0)
        {
            foreach(Transform t in _rimCheckTranforms)
            {
                Gizmos.DrawIcon(t.position, "Rim check point");
            }
        }
        else
        {
            foreach(Vector3 p in GetRimPoints(_rimCheckPoints, _rimRadius))
            {
                Gizmos.DrawIcon(p, "Rim check point");
            }
        }

        Gizmos.DrawIcon(_liquidTopTransform.position, "Liquid top", true, Color.green);
    }
}
