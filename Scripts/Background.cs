using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    This class is used to transfer background object between scenes 
*/

public class Background : MonoBehaviour
{
    static Background instance;

    private void Start()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
            Destroy(gameObject);
    }
}
