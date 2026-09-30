using UnityEngine;

public struct GroundBeans
{
    public readonly float quality;
    public int tamps;

    public GroundBeans(float quality)
    {
        this.quality = quality;
        this.tamps = 0;
    }
}

public class Portafilter : MonoBehaviour
{
    public GroundBeans groundBeans;
    [SerializeField] private string _tamperTag = "Tamper";

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == _tamperTag)
        {
            groundBeans.tamps++;
            print(groundBeans.tamps);
        }
    }
}
