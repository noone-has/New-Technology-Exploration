using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class CoffeeMaker : MonoBehaviour
{
    [SerializeField] float speed = 0.05f;
    private Slider _progressSlider;
    private bool progressing = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _progressSlider = GetComponent<Slider>();
        _progressSlider.value = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (progressing)
        {
            _progressSlider.value += speed * Time.deltaTime;
            _progressSlider.value = Mathf.Clamp(_progressSlider.value, 0, 1);
        }
    }

    public void EnableProgression()
    {
        progressing = true;
    }

    public void DisableProgression()
    {
        progressing = false;
    }
}
