using System;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Room : MonoBehaviour
{
    public LevelGenerator LevelGenerator;
    private LevelGenerator.MapCell Cell;
    public event Action<Collider> SensorTriggered;

    public void Init(LevelGenerator generator)
    {
        LevelGenerator = generator;
        LevelGenerator.MapCell[,] map = LevelGenerator.getMap();
        Cell = map[(int)transform.position.x / 32, (int)transform.position.z / 32];
    }

    public void PlayerEntered(Collider other)
    {
        if (Cell.visited == false) { 
            SensorTriggered?.Invoke(other);
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (child.CompareTag("Gate"))
                {
                    Vector3 pos = child.localPosition;
                    pos.z = 0.002f;
                    child.localPosition = pos;
                }
            }
        }
    }
}
