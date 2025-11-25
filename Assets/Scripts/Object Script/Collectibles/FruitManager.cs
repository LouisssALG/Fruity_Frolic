using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FruitManager : MonoBehaviour
{
    public static FruitManager instance;
    
    private int fruits;
    [SerializeField] private TMP_Text fruitsDisplay;
    [SerializeField] private TMP_Text gameOverFruitDisplay;
    [SerializeField] private int requiredFruits; // Number of fruits required to proceed

    private void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
    }

    private void OnGUI()
    {
        fruitsDisplay.text = fruits.ToString();
        gameOverFruitDisplay.text = fruits.ToString();
    }

    public void ChangeFruits(int amount)
    {
        fruits += amount;
    }

    public bool HasEnoughFruits()
    {
        return fruits >= requiredFruits;
    }

    public void SetRequiredFruits(int amount)
    {
        requiredFruits = amount;
    }
    public void ResetFruits()
    {
        fruits = 0;  // Reset fruit count
        UpdateFruitDisplay();  // Update UI display
    }

    private void UpdateFruitDisplay()
    {
        if (fruitsDisplay != null)
        {
            fruitsDisplay.text = fruits.ToString() + " / " + requiredFruits;
        }
        if (gameOverFruitDisplay != null)
        {
            gameOverFruitDisplay.text = fruits.ToString() + " / " + requiredFruits;
        }
    }
}
