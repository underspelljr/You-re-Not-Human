using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseBehaviour : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject SettingsMenu;
    public AudioSource PausePing;
    public bool isPaused = false;
    public bool isOnSettings = false;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                if (isOnSettings)
                {
                    Time.timeScale = 1f;
                    MainMenu.SetActive(false);
                    SettingsMenu.SetActive(false);
                    isPaused = false;
                    isOnSettings = false;
                }
                Time.timeScale = 1f;
                MainMenu.SetActive(false);
                isPaused = false;
            }
            else
            {
                PausePing.Play();
                Time.timeScale = 0f;
                MainMenu.SetActive(true);
                isPaused = true;
            }
        }
    }
    public void Resume()
    {
        Time.timeScale = 1f;
        MainMenu.SetActive(false);
        isPaused = false;
    }
    public void Settings()
    {
        isOnSettings = true;
        MainMenu.SetActive(false);
        SettingsMenu.SetActive(true);
    }
}
