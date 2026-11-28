
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Berry : MonoBehaviour
{
    public Vector3 lastPos = new Vector3();
    public bool active = true;
    public void Awake()
    {
        lastPos = transform.position;
    }

    public void Update()
    {
        lastPos = transform.position;
    }
}