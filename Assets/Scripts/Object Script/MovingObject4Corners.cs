using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingObject4Corners : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public Transform pointC;
    public Transform pointD;
    public float moveSpeed = 2f;

    private List<Transform> points;
    private int currentTargetIndex = 0;
    private float t = 0f;

    void Start()
    {
        points = new List<Transform> { pointA, pointB, pointC, pointD };
        transform.position = points[0].position;
    }

    void Update()
    {
        // Increment time factor
        t += moveSpeed * Time.deltaTime;

        // Apply easing
        float easedT = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t));

        // Get current and next target points
        Transform currentPoint = points[currentTargetIndex];
        Transform nextPoint = points[(currentTargetIndex + 1) % points.Count];

        // Move object
        transform.position = Vector3.Lerp(currentPoint.position, nextPoint.position, easedT);

        // If reached the target, move to the next one
        if (t >= 1f)
        {
            t = 0f;
            currentTargetIndex = (currentTargetIndex + 1) % points.Count;
        }
    }
}
