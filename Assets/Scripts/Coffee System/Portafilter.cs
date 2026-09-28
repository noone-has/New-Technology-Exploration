using UnityEngine;

public struct GroundBeans
{
    public readonly float quality;

    public GroundBeans(float quality)
    {
        this.quality = quality;
    }
}

public class Portafilter : MonoBehaviour
{
    public GroundBeans groundBeans;
}
