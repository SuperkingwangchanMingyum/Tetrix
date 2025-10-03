using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/*
    This is main menu class
    Here we initialize our data and handle settings buttons
*/

public class Menu : MonoBehaviour
{
    public GameObject settingsContainer;

    public Button soundButton;
    public Button musicButton;

    public Text level;

    private List<GameObject> blocks;

    void Start()
    {
        // Load saved data from the storage
        Storage.Init();
        Storage.GetMaxLevel();

        SetSettings();

        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayMusic();

        level.text = "LEVEL " + Globals.CURRENT_LEVEL;

        StartCoroutine(SpawnBlocks());
    }


    // Start previously played level or last unlocked
    public void StartGame(bool isFreeMode)
    {
        if (isFreeMode)
            Globals.FREE_MODE = true;
        else
            Globals.FREE_MODE = false;

        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Game");
    }

    // Open select level screen
    public void SelectLevel()
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Level Select");
    }

    // Open gallery screen
    public void OpenGallery()
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Gallery");
    }

    // Spawn random blocks as a background
    IEnumerator SpawnBlocks()
    {
        FindObjectOfType<Spawner>().LoadBlocks();

        while (true)
        {
            FindObjectOfType<Spawner>().SpawnMenu();
            yield return new WaitForSeconds(0.3f);
        }
    }

    // Open/close settings submenu
    public void ShowSettings()
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();

        if (!settingsContainer.activeSelf)
            settingsContainer.SetActive(true);
        else
            settingsContainer.SetActive(false);
    }

    // Restore settings values from the storage
    private void SetSettings()
    {
        if (Storage.LoadMusic())
        {
            musicButton.transform.GetChild(0).gameObject.SetActive(false);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteMusic(false);
        }
        else
        {
            musicButton.transform.GetChild(0).gameObject.SetActive(true);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteMusic(true);
        }

        if (Storage.LoadSound())
        {
            soundButton.transform.GetChild(0).gameObject.SetActive(false);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteSounds(false);
        }
        else
        {
            soundButton.transform.GetChild(0).gameObject.SetActive(true);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteSounds(true);
        }
    }

    // Handle music button
    public void EnableMusic()
    {
        if (Storage.LoadMusic())
        {
            musicButton.transform.GetChild(0).gameObject.SetActive(true);
            Storage.SaveMusic(false);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteMusic(true);
        }
        else
        {
            musicButton.transform.GetChild(0).gameObject.SetActive(false);
            Storage.SaveMusic(true);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteMusic(false);
        }
    }

    // Handle sound button
    public void EnableSound()
    {
        if (Storage.LoadSound())
        {
            soundButton.transform.GetChild(0).gameObject.SetActive(true);
            Storage.SaveSound(false);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteSounds(true);

        }
        else
        {
            soundButton.transform.GetChild(0).gameObject.SetActive(false);
            Storage.SaveSound(true);
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().MuteSounds(false);
        }
    }

    // Share buttons
    public void Share(string type)
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();

        switch (type)
        {
            case "facebook": GameObject.FindGameObjectWithTag("SocialManager").GetComponent<Social>().ShartWithFacebook(); break;
            case "twitter": GameObject.FindGameObjectWithTag("SocialManager").GetComponent<Social>().ShareWithTwitter(); break;
            case "google": GameObject.FindGameObjectWithTag("SocialManager").GetComponent<Social>().ShareWithGoogle(); break;
        }
    }
}