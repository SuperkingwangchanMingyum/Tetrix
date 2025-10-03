using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
    This class is responsible for all sounds in the game
    It provides sound for taps, level end, block set and background music
*/

public class Sound : MonoBehaviour
{
    private AudioSource background;
    private AudioSource block;
    private AudioSource levelEnd;
    private AudioSource tap;
    private AudioSource row;
    private AudioSource star;

    static Sound instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this; 
            DontDestroyOnLoad(gameObject);

            background = transform.Find("Background").GetComponent<AudioSource>();
            block = transform.Find("Block").GetComponent<AudioSource>();
            levelEnd = transform.Find("Levelend").GetComponent<AudioSource>();
            tap = transform.Find("Tap").GetComponent<AudioSource>();
            star = transform.Find("Star").GetComponent<AudioSource>();
            row = transform.Find("Row").GetComponent<AudioSource>();
        }
        else if (instance != this)
            Destroy(gameObject);
    }

    public void PlayMusic()
    {
        if (background.isPlaying) return;
        background.Play();
    }

    // Block fall sound
    public void PlayBlock()
    {
        block.Play();
    }

    // Level end sound
    public void PlayLevelEnd()
    {
        levelEnd.Play();
    }

    // Buttons sound
    public void PlayTap()
    {
        tap.Play();
    }

    // Row filled sound
    public void PlayRow()
    {
        row.Play();
    }

    // Star gained sound
    public void PlayStar()
    {
        star.Play();
    }

    // Mute or unmute music
    public void MuteMusic(bool mute)
    {
        if (mute)
            background.mute = true;
        else
            background.mute = false;
    }

    // Mute or unmute sounds
    public void MuteSounds(bool mute)
    {
        if (mute)
        {
            block.mute = true;
            levelEnd.mute = true;
            tap.mute = true;
            row.mute = true;
            star.mute = true;
        }
        else
        {
            block.mute = false;
            levelEnd.mute = false;
            tap.mute = false;
            row.mute = false;
            star.mute = false;
        }
    }
}
