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
}
