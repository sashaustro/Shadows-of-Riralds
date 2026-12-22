using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Room parent;
    public List<GameObject> enemies = new List<GameObject>();
    private readonly System.Random rand = new System.Random();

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
        if (enemies.Count > 0)
        {

            GameObject enemy = Instantiate(enemies[rand.Next(0, enemies.Count)], transform.position, Quaternion.identity);
        }
    }
}
