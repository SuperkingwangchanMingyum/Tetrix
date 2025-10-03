using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/*
    This class is responsible for a gallery screen. It's like achievements screen in our game
    Player can find here all unlocked heroes
*/

public class Gallery : MonoBehaviour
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
            levelContainer[i].transform.Find("Share").GetComponent<Button>().onClick.AddListener(delegate { Share(level); });

			// Level is marked as completed and open when player gets 3 stars 
			if (levels[i] == 3)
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

    // Spawn random blocks as a background
    IEnumerator SpawnBlocks()
    {
        while (true)
        {
            FindObjectOfType<Spawner>().SpawnMenu();
            yield return new WaitForSeconds(0.3f);
        }
    }

    // Share selected hero 
    public void Share(int id)
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();

        if (Storage.LoadLevel(id) != -1)
        {
            GameObject.FindGameObjectWithTag("SocialManager").GetComponent<Social>().ShareImage(id);
		}
	}

	// Back button is pressed. Go back to menu
	public void Back()
    {
        GameObject.FindGameObjectWithTag("SoundManager").GetComponent<Sound>().PlayTap();
        SceneManager.LoadScene("Menu");
    }
}
