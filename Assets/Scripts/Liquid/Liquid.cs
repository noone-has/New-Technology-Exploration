using System.Collections.Generic;
using UnityEngine;

public class Liquid : MonoBehaviour
{
    [SerializeField] protected float _spillSpeed;
    [SerializeField] protected float _startFillValue;
    [Tooltip("Degrees of extra tilt on top of the tilt angle that is accepted.")]
    [SerializeField] protected float _spillBuffer = 0;
    [Tooltip("Number of points that will be used to determine if the liquid should spill.")]
    [SerializeField] protected int _rimCheckPoints = 16;
    [Tooltip("Radius of the rim")]
    [SerializeField] protected float _rimRadius;
    [Tooltip("This transform is used for determining the height of the rim of the cup. Position it there before playing.")]
    [SerializeField] protected Transform _rimTop;
    [Tooltip("This transform is used for determining the bottom the cup. Position it there before playing.")]
    [SerializeField] protected Transform _cupBottom;
    [Tooltip("This transform is used for determining the height of the bottom of the cup. Position it there before playing.")]
    [SerializeField] protected Transform _liquidTopTransform;
    [Tooltip("Renderer of the liquid object that has the liquid shader.")]
    [SerializeField] protected Renderer _liquidRenderer;


    [SerializeField] protected Color _liquidColor;
    public Color liquidColor
    {
        get { return _liquidColor; }
        set { _liquidColor = value; }
    }

    protected List<Transform> _rimCheckTranforms = new();
    protected List<Transform> _cupBottomCheckTransforms = new();

    public float liquidSurfaceYDelta;

    void Start()
    {
        //instantiate the points for checking the rim
        foreach(Vector3 spawnPos in GetCirclePoints(_rimCheckPoints, _rimRadius, _rimTop))
        {
            GameObject newPoint = new GameObject();
            newPoint.transform.SetParent(transform);
            newPoint.transform.position = spawnPos;
            _rimCheckTranforms.Add(newPoint.transform);
        }
        foreach(Vector3 spawnPos in GetCirclePoints(_rimCheckPoints, _rimRadius, _cupBottom))
        {
            GameObject newPoint = new GameObject();
            newPoint.transform.SetParent(transform);
            newPoint.transform.position = spawnPos;
            _cupBottomCheckTransforms.Add(newPoint.transform);
        }
    }

    Vector3[] GetCirclePoints(int pointNum, float radius, Transform baseTransform)
    {
        Vector3[] points = new Vector3[pointNum];

        for(int i = 0; i < _rimCheckPoints; i++)
        {
            float radians = 2 * Mathf.PI / _rimCheckPoints * i;

            float vertical = Mathf.Sin(radians);
            float horizontal = Mathf.Cos(radians);

            Vector3 spawnPoint = new Vector3(horizontal, 0, vertical);
            spawnPoint *= radius;

            spawnPoint = baseTransform.position + spawnPoint;

            points[i] = spawnPoint;
        }

        return points;
    }

    Transform GetLowestTransform(List<Transform> transforms)
    {
        Transform lowestTransform = transforms[0];

        foreach(Transform t in transforms)
        {
            if(t.position.y < lowestTransform.position.y)
            {
                lowestTransform = t;
            }
        }

        return lowestTransform;
    }

    void Update()
    {
        UpdateFillValue();
        //Logger.LogDebug(IsEmpty().ToString());
        //make the _liquidTopTransform stay in the center of the cup to avoid funky desync.
        Vector3 adjustedPos = _liquidTopTransform.position;
        adjustedPos.x = transform.position.x;
        adjustedPos.z = transform.position.z;
        _liquidTopTransform.position = adjustedPos;

        //shadergraph variables are referenced with a _ prefix thats just how it is.
        _liquidRenderer.material.SetColor("_SideColor", _liquidColor);
        _liquidRenderer.material.SetFloat("_SurfaceWorldY", _liquidTopTransform.position.y);

        if(Score.instance.ScoringPhase == ScoringPhase.Drinking && IsEmpty())
        {
            print("end game");
            Score.instance.EndGameAndDisplayScore();
        }
    }

    private void UpdateFillValue()
    {
        Transform rimCheckTransform = GetLowestTransform(_rimCheckTranforms);
        float positionDelta = _liquidTopTransform.position.y - rimCheckTransform.position.y;

        //update this public variable for other classes to use.
        liquidSurfaceYDelta = positionDelta;

        if (positionDelta > 0f)
        {
            //update the liquids' surface Y position.
            EditSurfaceY(-_spillSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// Changes the Y value of the liquid surface. In other words it changes the fill of the fluid.
    /// </summary>
    /// <param name="delta">Value to change to Y by.</param>
    public void EditSurfaceY(float delta)
    {
        Vector3 newPos = _liquidTopTransform.position;
        newPos.y += delta;
        _liquidTopTransform.position = newPos;
    }

    bool IsEmpty()
    {
        Transform lowestBottomCheckTransform = GetLowestTransform(_cupBottomCheckTransforms);

        return lowestBottomCheckTransform.position.y > _liquidTopTransform.position.y;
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
            foreach(Transform t in _cupBottomCheckTransforms)
            {
                Gizmos.DrawIcon(t.position, "Rim check point");
            }
        }
        else
        {
            foreach(Vector3 p in GetCirclePoints(_rimCheckPoints, _rimRadius, _rimTop))
            {
                Gizmos.DrawIcon(p, "Rim check point");
            }
            foreach(Vector3 p in GetCirclePoints(_rimCheckPoints, _rimRadius, _cupBottom))
            {
                Gizmos.DrawIcon(p, "Rim check point");
            }
        }

        Gizmos.DrawIcon(_liquidTopTransform.position, "Liquid top", true, Color.green);
    }
}
