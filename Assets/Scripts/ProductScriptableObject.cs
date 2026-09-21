using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Product", menuName = "Scriptable Objects/Product UI")]
public class ProductScriptableObject : ScriptableObject
{
    [SerializeField] private string _productTitle;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private float _price;

    public string ProductTitle => _productTitle;
    public Sprite Sprite => _sprite;
    public string Price => "€"+_price.ToString();
}
