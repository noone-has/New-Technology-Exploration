using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ProductUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _productTitle;
    [SerializeField] private TMP_Text _productPrice;
    [SerializeField] private Image _image;

    [SerializeField] private ProductScriptableObject _product;

    [SerializeField] private UnityEvent<ProductScriptableObject> _onOrdered;

    void OnEnable()
    {
        _productTitle.text = _product.ProductTitle;
        _productPrice.text = _product.Price;
        _image.sprite = _product.Sprite;
    }

    public void Order()
    {
        _onOrdered.Invoke(_product);
    }
}
