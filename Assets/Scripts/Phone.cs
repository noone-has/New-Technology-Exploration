using UnityEngine;
using UnityEngine.UI;

public class Phone : MonoBehaviour
{
    [SerializeField] private GameObject tempObject;
    public void SpawnProduct(ProductScriptableObject product)
    {
        Instantiate(tempObject, new Vector3(0,50,0), Random.rotation);
        print(product.ProductTitle);
    }
}
