using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxTracker : MonoBehaviour
{
     [SerializeField] private int value = 1;
     private bool hasTriggered;

    private BoxManager boxManager;

    private void Start()
    {
        boxManager = BoxManager.instance;   
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            boxManager.ChangeBoxes(value);
            Destroy(gameObject);
        }
    }
}
