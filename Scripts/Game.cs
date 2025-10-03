using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/*
    This class is responsible for a gameplay UI, controls, scoring and other logic
*/

public class Game : MonoBehaviour
{
    public static Game instance;

    private float accuracy;
    public Slider progress;
    public Image stars;

    public Text level;
    public Text scoreText;
    public Text highscoreText;
    public Text levelCompleted;

    public Button musicButton, soundButton;

    public GameObject nextBlockImage;

    // Determines how much rows must be filled to complete level
    private int levelGoal;

    private float[] starsPercentage = { 0.6f, 0.8f, 1f };

    private int currentScore = 0;

    void Start()
    {
        instance = this;

        // Check game mode, hide unnecessary UI if it's free mode
        if (Globals.FREE_MODE)
        {
            progress.gameObject.SetActive(false);
            stars.gameObject.SetActive(false);

            level.text = "FREE MODE";
        }
        else
        {
            level.text = "LEVEL " + Globals.CURRENT_LEVEL;

            // Every 10 levels goal increases by 5
            levelGoal = (Globals.CURRENT_LEVEL % 10 + 1) * 5;

            progress.maxValue = levelGoal;
            progress.value = 0;
        }

        UpdateScore();

        SpawnBlock();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            MoveLeft();
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            MoveRight();
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            Rotate();
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            MoveDown();
    }

    // Spawn a new block inside game field and display next block as image
    public void SpawnBlock()
    {
        FindObjectOfType<Spawner>().Spawn();

        if (nextBlockImage.transform.childCount != 0)
            Destroy(nextBlockImage.transform.GetChild(0).gameObject);

        GameObject next = Instantiate(FindObjectOfType<Spawner>().WhichIsNext(), Vector3.zero, Quaternion.identity);
        next.transform.SetParent(nextBlockImage.transform);
        next.transform.localPosition = Vector3.zero;
        next.transform.localScale = Vector3.one;
    }

    public void MoveLeft()
    {
        FindObjectOfType<Block>().Left();
    }

    public void MoveRight()
    {
        FindObjectOfType<Block>().Right();
    }

    public void MoveDown()
    {
        FindObjectOfType<Block>().Down();
    }

    public void Rotate()
    {
        FindObjectOfType<Block>().Rotate();
    }

    // Add points and update stars indicator
    public void AddPoints() {
        currentScore += 1;

        if (currentScore >= Globals.HIGHSCORE)
        {
            Globals.HIGHSCORE = currentScore;
            Storage.SaveHighscore();
        }

        UpdateScore();

        if (!Globals.FREE_MODE)
        {
            progress.value += 1;

            // Level completed for 60%
            if (progress.value / levelGoal > starsPercentage[0] && Globals.LEVEL_STARS == 0)
            {
                stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 1");
                Globals.LEVEL_STARS = 1;
                GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayStar();
            }

            // Level completed for 80%
            if (progress.value / levelGoal > starsPercentage[1] && Globals.LEVEL_STARS == 1)
            {
                stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 2");
                Globals.LEVEL_STARS = 2;
                GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayStar();
            }

            // Level completed for 100%
            if (progress.value / levelGoal >= starsPercentage[2] && Globals.LEVEL_STARS == 2)
            {
                stars.sprite = Resources.Load<Sprite>("Graphics/UI/Stars 3");
                stars.GetComponent<Pulse>().enabled = true;
                Globals.LEVEL_STARS = 3;
                GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayStar();

                levelCompleted.gameObject.SetActive(true);
                levelCompleted.GetComponent<Pulse>().enabled = true;

                StartCoroutine(EndLevel(3f));
            }
        }

        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayRow();
    }

    // Update scores text
    private void UpdateScore()
    {
        scoreText.text = currentScore.ToString();
        highscoreText.text = Globals.HIGHSCORE.ToString();
    }

    // Load Level End scene
    public IEnumerator EndLevel(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Multiply score by 10 to get final accuracy as 1-100% 
        Globals.LEVEL_ACCURACY = (int)progress.value * 10;
        SceneManager.LoadScene("Level End");
    }

    // Load Menu scene
    public void BackToMenu()
	{
		GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
		SceneManager.LoadScene("Menu");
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
}
