using UnityEngine;

public class RoomCollider : MonoBehaviour
{
    private Room parent;

    private void Awake()
    {
        parent = GetComponentInParent<Room>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            parent?.PlayerEntered(other);
        }
    }
}
