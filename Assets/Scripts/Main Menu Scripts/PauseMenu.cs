using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    public static PauseMenu instance;
    public int EscCtr = 0;
    void Update()
    {
        if(EscCtr == 0f && Input.GetKeyDown(KeyCode.Escape))
        {
            Pause();
        } 
        else if (EscCtr == 1f && Input.GetKeyDown(KeyCode.Escape))
        {
            Resume();
        }  
    }

    public void Pause() 
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        if (EscCtr == 0) EscCtr = 1; 
    }

    public void Resume()   
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        if (EscCtr == 1) EscCtr = 0;

    }

    public void Home(int sceneID)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneID);
        EscCtr = 0;
    }

    public void Restart(int sceneID)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
        EscCtr = 0;
    }
}
