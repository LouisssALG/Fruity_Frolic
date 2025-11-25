using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingMovement : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 45f;
    [SerializeField] private Transform rotateAround;
    // Update is called once per frame
    void Update()
    {
        //Makes an Object spin around an object
        this.transform.RotateAround(rotateAround.position, Vector3.forward, spinSpeed * Time.deltaTime);

        //makes the object appear upright as it spins around an object
        transform.rotation = Quaternion.identity;
    }
}
