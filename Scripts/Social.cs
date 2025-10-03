using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    Implement your social share logic inside this class
*/

public class Social : MonoBehaviour
{
    static Social instance;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
            Destroy(gameObject);
    }

    public void ShartWithFacebook()
    {
        Debug.Log("Facebook share button");
    }

    public void ShareWithTwitter()
    {
        Debug.Log("Twitter share button");
    }

    public void ShareWithGoogle()
    {
        Debug.Log("Google share button");
    }

    public void ShareImage(int id)
    {
        Debug.Log("Image share button");

        /*
            For example:
                you can send link to your game like "The most superhero tetris game! https://apps.apple.com/app/idxxxxxxxxxx"
                or you can even attach some image from "Assets/Resources/
        */
    }
}
