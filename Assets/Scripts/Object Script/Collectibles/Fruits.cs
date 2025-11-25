using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruits : MonoBehaviour, Items
{
    public void Collect()
    {
        Destroy(gameObject);
    }
}
