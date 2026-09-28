using UnityEngine;

public enum GrindSize
{
    Fine,
    Medium,
    Coarse,
}

[CreateAssetMenu(fileName="New Coffee Type", menuName="Coffee/CoffeeType")]
public class GrindType : ScriptableObject
{
    [Tooltip("Size of the grind.")]
    public GrindSize size;

    [Tooltip("Time it takes to make this grind in seconds.")]
    public float duration;

    [Tooltip("Factor of 0-1 of how fine the Coffee is, or how far you have to grind the beans for this.")]
    [Range(0f,1f)]
    public float groundness;
}
