using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButton : MonoBehaviour
{
    [SerializeField] GameObject howToPlayMenu;
    [SerializeField] GameObject creditsMenu;
    [SerializeField] GameObject levelSelectMenu;
    public static MainMenuButton instance;
    public int EscCtr = 0;

    void Update()
    {
        if(EscCtr == 0f && Input.GetKeyDown(KeyCode.Escape))
        {
            removePanel();
        } 
        else if (EscCtr == 1f && Input.GetKeyDown(KeyCode.Escape))
        {
            removePanel();
        }
    }

    public void LevelSelect()
    {
        levelSelectMenu.SetActive(true);
        EscCtr = 1;
    }

    public void LevelLoad(int sceneID)
    {
        SceneManager.LoadScene(sceneID);
    }

    public void howToPlay()
    {
        howToPlayMenu.SetActive(true);
        EscCtr = 1;
    }

    public void startGame(int sceneID)
    {
        SceneManager.LoadScene(sceneID);
    }

    public void Credits()
    {
        creditsMenu.SetActive(true);
        EscCtr = 1;
    }

    public void removePanel()
    {
        howToPlayMenu.SetActive(false);
        creditsMenu.SetActive(false);
        levelSelectMenu.SetActive(false);
    }
}

