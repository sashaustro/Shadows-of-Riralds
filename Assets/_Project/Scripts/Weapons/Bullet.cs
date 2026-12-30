using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private float lifeTime = 4f;

    private Rigidbody rb;
    private bool initialized;
    private float spawnTime;
    private float damage;

    public void Awake()
    {
        spawnTime = Time.time;
        rb = GetComponent<Rigidbody>();
    }

    public void Init(Vector3 direction, float damage)
    {
        this.damage = damage;
        initialized = true;

        Vector3 dir = direction.sqrMagnitude > 0.0001f ? direction.normalized : transform.forward;
        transform.rotation = Quaternion.LookRotation(dir);

        rb.linearVelocity = dir * speed;
    }

    public void Update()
    {
        if (!initialized) return;

        if (spawnTime + lifeTime < Time.time) { 
            Destroy(gameObject);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        GameObject other = collision.gameObject;

        if (other.tag != "Player")
        {
            if (other.TryGetComponent<Enemy>(out var enemy))
            {
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
