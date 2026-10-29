using UnityEngine;

public class InfoUI : MonoBehaviour
{
    [SerializeField] private GameObject _doneUIGameObject;

    void Start()
    {
        _doneUIGameObject.SetActive(false);
    }

    public void ShowDoneUI()
    {
        _doneUIGameObject.SetActive(true);
    }

    public void ShowDoneUI(bool enable)
    {
        _doneUIGameObject.SetActive(enable);
    }
}
