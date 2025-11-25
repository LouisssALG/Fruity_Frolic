using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitTracker : MonoBehaviour
{
    [SerializeField] private int value = 1;
    private bool hasTriggered;

    private FruitManager fruitManager;

    private void Start()
    {
        fruitManager = FruitManager.instance;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            fruitManager.ChangeFruits(value);
            Destroy(gameObject);
        }
    }
}
