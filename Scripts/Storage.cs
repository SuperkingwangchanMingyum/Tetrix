using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    This class is responsible for data persitance
    I have used default PlayerPrefs as a storage, but you should think about more secure solution to prevent cheating among players
*/

public static class Storage
{

	// Initialize function
	// It's called every time game is launched
	// It checks if the game is launched at the first time. If it's true it creates default levels data
	public static void Init()
	{
		if (!PlayerPrefs.HasKey("level_1"))
		{
			for (int i = 0; i < Globals.MAX_LEVEL; i++)
			{
				// Make only first level available to play. Others should be closed for now
				if (i == 0)
					PlayerPrefs.SetInt("level_" + (i + 1), 0);
				else
					PlayerPrefs.SetInt("level_" + (i + 1), -1);

                if (i < 6)
                    PlayerPrefs.SetInt("level_" + (i + 1), 3);

                if (i == 6)
                    PlayerPrefs.SetInt("level_" + (i + 1), 0);
            }
		}

		if (!PlayerPrefs.HasKey("current_level"))
			PlayerPrefs.SetInt("current_level", 1);

		if (!PlayerPrefs.HasKey("sound"))
			PlayerPrefs.SetInt("sound", 1);

		if (!PlayerPrefs.HasKey("music"))
			PlayerPrefs.SetInt("music", 1);

        if (!PlayerPrefs.HasKey("highscore"))
            PlayerPrefs.SetInt("highscore", 15);

        Globals.CURRENT_LEVEL = LoadCurrentLevel();
        Globals.HIGHSCORE = LoadHighscore();
	}

	// Get last played level from the storage
	public static int LoadCurrentLevel()
	{
		return PlayerPrefs.GetInt("current_level");
	}

	// Save last played level
	public static void SaveCurrentLevel()
	{
		PlayerPrefs.SetInt("current_level", Globals.CURRENT_LEVEL);
	}

    // Get current highscore
    public static int LoadHighscore()
    {
        return PlayerPrefs.GetInt("highscore");
    }

    // Save new highscore
    public static void SaveHighscore()
    {
        PlayerPrefs.SetInt("highscore", Globals.HIGHSCORE);
    }

    // Retrieves information about music to check if it's enabled or disabled
    public static bool LoadMusic()
	{
		return PlayerPrefs.GetInt("music") == 1;
	}

	// Retrieves information about sound to check if it's enabled or disabled
	public static bool LoadSound()
	{
		return PlayerPrefs.GetInt("sound") == 1;
	}

	// Save music status
	public static void SaveMusic(bool value)
	{
		PlayerPrefs.SetInt("music", value ? 1 : 0);
	}

	// Save sound status
	public static void SaveSound(bool value)
	{
		PlayerPrefs.SetInt("sound", value ? 1 : 0);
	}

	// Load all levels information
	public static List<int> LoadLevels()
	{
		List<int> levels = new List<int>();

		for (int i = 0; i < Globals.MAX_LEVEL; i++)
			levels.Add(PlayerPrefs.GetInt("level_" + (i + 1)));

		return levels;
	}

	// Load single level information by index
	public static int LoadLevel(int level)
	{
		return PlayerPrefs.GetInt("level_" + level);
	}

	// Save level information
	public static void SaveLevel(int level, int stars)
	{
		PlayerPrefs.SetInt("level_" + level, stars);
	}

    // Get the last level with 3 stars
    public static int GetMaxLevel()
    {
        List<int> levels = new List<int>();

        for (int i = 0; i < Globals.MAX_LEVEL; i++)
            levels.Add(PlayerPrefs.GetInt("level_" + (i + 1)));

        return levels.LastIndexOf(3) + 1;
    }
}