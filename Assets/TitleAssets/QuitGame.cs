using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitGame : MonoBehaviour
{

    public void QuitNow()
    {
        Application.Quit();
        Debug.Log("Game's Exiting");
    }
}
