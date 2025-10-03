using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    This class allows you to manage game pause/resume/exit behaviour
    It is also used to transfer Exit object between scenes 
*/

public class Exit : MonoBehaviour
{
    static Exit instance;

    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
            Destroy(gameObject);
    }

    void OnApplicationPause(bool pauseStatus)
    {
        // Simply quit the game when it goes to background
        if (pauseStatus)
            Application.Quit();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        // Implement your logic when the game comes from background
    }
}
