using UnityEngine;
using TMPro;

public class watchtime : MonoBehaviour
{
    public TMP_Text timeText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeText.text = System.DateTime.Now.ToString("HH:mm:ss");
    }
}
