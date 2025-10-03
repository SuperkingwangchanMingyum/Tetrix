using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/*
    This class is responsible for a post game logic. Here we can go to select level menu, restart level or start the next one
*/

public class LevelEnd : MonoBehaviour
{
    public static LevelEnd instance;

    public Text title;
    public Text accuracy;
    public Text message;

    public Button next;

    public Image stars;

    void Start()
    {
        instance = this;

        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayLevelEnd();

        accuracy.text = "ACCURACY " + Globals.LEVEL_ACCURACY + "%";

        // Disable next level button if it is already the last level
        if (Globals.CURRENT_LEVEL == Globals.MAX_LEVEL)
            next.gameObject.SetActive(false);
        else
            next.gameObject.SetActive(true);

        if (!CheckNextLevel())
            CheckStars();

        StartCoroutine(SpawnBlocks());
    }

    // Check final level accuracy and set appropriate stars count
    private void CheckStars()
    {
        if (Globals.LEVEL_STARS == 3)
            ThreeStars();
        else if (Globals.LEVEL_STARS == 2)
            TwoStars();
        else if (Globals.LEVEL_STARS == 1)
            OneStar();
        else if (Globals.LEVEL_STARS == 0)
            ZeroStars();
    }

    // Next four functions do same things
    // Set final title
    // Loading stars sprite
    // Saving level progress to the storage
    // If player has 3 stars next level becomes available
    // Show/hide failure message
    private void ThreeStars()
    {
        title.text = "PERFECT!";
        stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 3");
        Storage.SaveLevel(Globals.CURRENT_LEVEL, 3);
        if (Globals.CURRENT_LEVEL != Globals.MAX_LEVEL)
            Storage.SaveLevel(Globals.CURRENT_LEVEL + 1, 0);
        next.interactable = true;
        message.gameObject.SetActive(false);
    }

    private void TwoStars()
    {
        title.text = "WELL DONE!";
        stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 2");
        Storage.SaveLevel(Globals.CURRENT_LEVEL, 2);
        next.interactable = false;
        message.gameObject.SetActive(true);
    }

    private void OneStar()
    {
        title.text = "NOT BAD!";
        stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 1");
        Storage.SaveLevel(Globals.CURRENT_LEVEL, 1);
        next.interactable = false;
        message.gameObject.SetActive(true);
    }

    private void ZeroStars()
    {
        title.text = "TRY AGAIN";
        stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 0");
        Storage.SaveLevel(Globals.CURRENT_LEVEL, 0);
        next.interactable = false;
        message.gameObject.SetActive(true);
    }

    // Check if next level is already available
    // If it's true then we resave current level with 3 stars
    private bool CheckNextLevel()
    {
        if (Globals.CURRENT_LEVEL != Globals.MAX_LEVEL)
        {
            if (Storage.LoadLevel(Globals.CURRENT_LEVEL + 1) != -1)
            {
                stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 3");
                Storage.SaveLevel(Globals.CURRENT_LEVEL, 3);
                next.interactable = true;
                message.gameObject.SetActive(false);

                return true;
            }
        }

        return false;
    }

    // Go to select level screen
    public void SelectLevel()
    {
        if (Globals.LEVEL_STARS == 3)
        {
            Globals.CURRENT_LEVEL++;
            Storage.SaveCurrentLevel();
        }

        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Level Select");
    }

    // Restart current level
    public void Restart()
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Game");
    }

    // Start next level
    public void NextLevel()
    {
        Globals.CURRENT_LEVEL++;
        Storage.SaveCurrentLevel();

        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Game");
    }

    // Spawn random blocks as a background
    IEnumerator SpawnBlocks()
    {
        while (true)
        {
            FindObjectOfType<Spawner>().SpawnMenu();
            yield return new WaitForSeconds(0.3f);
        }
    }
}
