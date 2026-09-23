using UnityEngine;

public class Phone : MonoBehaviour
{
    [SerializeField] private GameObject tempObject;
    public void SpawnProduct(ProductScriptableObject product)
    {
        Instantiate(tempObject, new Vector3(0,20,0), Random.rotation);
        Logger.LogDebug(product.ProductTitle, transform);
    }
}
