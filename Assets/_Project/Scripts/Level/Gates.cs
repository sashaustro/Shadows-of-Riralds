using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Gates : MonoBehaviour
{
    private Room parent;

    private void Awake()
    {
        parent = GetComponentInParent<Room>();
    }

    private void OnEnable()
    {
        if (parent != null) parent.SensorTriggered += OnTriggered;
    }

    private void OnDisable()
    {
        if (parent != null) parent.SensorTriggered -= OnTriggered;
    }

    private void OnTriggered(Collider other)
    {
        
    }
}
