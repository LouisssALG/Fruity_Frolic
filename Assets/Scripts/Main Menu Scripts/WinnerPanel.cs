using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinnerPanel : MonoBehaviour
{
    [SerializeField] GameObject winnerPanel;
    [SerializeField] GameObject creditsPanel;
    public static WinnerPanel instance;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Trophy"))
        {
            Debug.Log("Winner Panel should appear");
            activeWinnerPanel();
        }
    }

    public void activeWinnerPanel()
    {
        winnerPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CreditsPanel()
    {
        creditsPanel.SetActive(true);
    }

    public void removePanel()
    {
        creditsPanel.SetActive(false);
    }
}
