using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/*
    This class allows us to start any level and check its status
*/

public class LevelSelect : MonoBehaviour
{
    private List<int> levels;

    public GameObject[] levelContainer;

    void Start()
    {
        // Retrieving all levels from the storage
        levels = Storage.LoadLevels();

        for (int i = 0; i < levels.Count; i++)
        {
            // Images and prefabs are named starting from 1 not 0
            int level = i + 1;

            levelContainer[i].transform.Find("Image").GetComponent<Text>().text = level.ToString();
            levelContainer[i].transform.Find("Next").GetComponent<Button>().onClick.AddListener(delegate { LoadLevel(level); });

            switch (levels[i])
            {
                case -1:
                    levelContainer[i].transform.Find("Stars").GetComponent<Image>().sprite = Resources.Load<Sprite>("Graphics/UI/Stars Inactive"); break;
                case 0:
                    levelContainer[i].transform.Find("Stars").GetComponent<Image>().sprite = Resources.Load<Sprite>("Graphics/UI/Stars Level 0"); break;
                case 1:
                    levelContainer[i].transform.Find("Stars").GetComponent<Image>().sprite = Resources.Load<Sprite>("Graphics/UI/Stars Level 1"); break;
                case 2:
                    levelContainer[i].transform.Find("Stars").GetComponent<Image>().sprite = Resources.Load<Sprite>("Graphics/UI/Stars Level 2"); break;
                case 3:
                    levelContainer[i].transform.Find("Stars").GetComponent<Image>().sprite = Resources.Load<Sprite>("Graphics/UI/Stars Level 3"); break;
            }

            // Level is available if it has 0, 1, 2, 3 stars. Closed levels are marked with -1
            if (levels[i] == 0 || levels[i] == 1 || levels[i] == 2 || levels[i] == 3)
            {
                levelContainer[i].transform.Find("Image").GetComponent<Text>().text = level.ToString();
                levelContainer[i].transform.Find("Lock").gameObject.SetActive(false);
            }
            else
            {
                levelContainer[i].transform.Find("Image").GetComponent<Text>().text = "?";
                levelContainer[i].transform.Find("Lock").gameObject.SetActive(true);
            }
        }

        StartCoroutine(SpawnBlocks());
    }

    // Load selected level if it's available
    public void LoadLevel(int id)
    {
        if (Storage.LoadLevel(id) != -1)
        {
            GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
            Globals.CURRENT_LEVEL = id;
            Storage.SaveCurrentLevel();
            SceneManager.LoadScene("Game");
        }
    }

    // Back to main menu
    public void Back()
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Menu");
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
