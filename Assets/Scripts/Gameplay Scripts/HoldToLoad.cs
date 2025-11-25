using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HoldToLoad : MonoBehaviour
{
    public float holdDuration = 1f; // How long to hold the button
    public Image fillCircle;
    
    private float holdTimer = 0;
    private bool isHolding = false;

    public static event Action OnHoldComplete;

    private bool onEndFlag = false;

    private void Update()
    {
            if (isHolding)
                    {  
                        holdTimer += Time.deltaTime;
                        fillCircle.fillAmount = holdTimer / holdDuration;

                        if (holdTimer >= holdDuration)
                        {
                            if (FruitManager.instance.HasEnoughFruits()) // Check if the player has collected enough fruits
                            {
                                OnHoldComplete?.Invoke();
                                LoadNextLevel();
                            }
                            else
                            {
                                Debug.Log("Not enough fruits collected!");
                            }
                            ResetHold();
                        }
                    }
    }

    // void OnTriggerEnter2D(Collider2D collision)
    // {
    //     if(collision.CompareTag("EndFlag"))
    //     {
    //         onEndFlag = true;
    //     }
    //     else onEndFlag = false;
    // }

    public void OnHold(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isHolding = true;
        }
        else if (context.canceled)
        {
            ResetHold();
        }
    }

    private void ResetHold()
    {
        isHolding = false;
        holdTimer = 0;
        fillCircle.fillAmount = 0;
    }

    private void LoadNextLevel()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings) 
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            Debug.Log("No more levels to load!");
        }
    }
}
