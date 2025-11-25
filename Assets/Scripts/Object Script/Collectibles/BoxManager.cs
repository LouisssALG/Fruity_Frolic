using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BoxManager : MonoBehaviour
{
    public static BoxManager instance;

    private int boxes;
    [SerializeField] private TMP_Text boxesDisplay;
    [SerializeField] private TMP_Text gameOverBoxesDisplay;
    [SerializeField] private int requiredBoxes; //boxes required per level (which is 1)

    private void Awake()
    {
        if(!instance)
        {
            instance = this;
        }
    }

    private void OnGUI()
    {
        boxesDisplay.text = boxes.ToString();
        gameOverBoxesDisplay.text = boxes.ToString();
    }

    public void ChangeBoxes(int amount)
    {
        boxes += amount;
    }

    public bool HasEnoughBoxes()
    {
        return boxes >= requiredBoxes;
    }

    public void SetRequiredBoxes(int amount)
    {
        requiredBoxes = amount;
    }

    public void ResetBoxes()
    {
        boxes = 0;
        UpdateBoxesDisplay();
    }

    private void UpdateBoxesDisplay()
    {
        if (boxesDisplay != null)
        {
            boxesDisplay.text = boxes.ToString() + " / " + requiredBoxes;
        }
        if (gameOverBoxesDisplay != null)
        {
            gameOverBoxesDisplay.text = boxes.ToString() + " / " + requiredBoxes;
        }
    }
}
