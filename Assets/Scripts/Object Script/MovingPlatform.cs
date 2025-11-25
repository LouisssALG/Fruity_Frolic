using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;
    
    private Vector3 nextPosition;
    private float t = 0f;
    private bool movingToB = true;

    void Start()
    {
        nextPosition = pointB.position;
    }

    void Update()
    {
        // Increment time factor based on direction
        t += (movingToB ? 1 : -1) * moveSpeed * Time.deltaTime;

        // Apply easing: slow down near start and end points
        float easedT = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));

        // Move using Lerp with easing effect
        transform.position = Vector3.Lerp(pointA.position, pointB.position, easedT);

        // Reverse direction when reaching a destination
        if (t >= 1f)
        {
            t = 1f;
            movingToB = false;
        }
        else if (t <= 0f)
        {
            t = 0f;
            movingToB = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.parent = transform;
        }
    }

    private void OnCollisionExit2D(Collision2D other) 
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.transform.parent = null;
        }    
    }
}
