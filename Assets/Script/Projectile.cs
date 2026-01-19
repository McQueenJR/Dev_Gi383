using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("State")]
    public bool isReflected = false;

    [Header("Stats")]
    public float speed = 12f;
    public int damage = 1;
    public float lifeTime = 5f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // ใช้ยิง + ใช้ตอน Parry
    public void Launch(Vector3 direction)
    {
        rb.velocity = direction.normalized * speed;
    }

    void OnTriggerEnter(Collider other)
    {
        // 🛡️ ชน Parry
        if (!isReflected && other.CompareTag("Parry"))
        {
            Reflect(other.transform);
            return;
        }

        // 💀 ชนผี (หลัง Parry)
        if (isReflected && other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyAI>()?.TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    void Reflect(Transform parry)
    {
        isReflected = true;

        Camera cam = Camera.main;
        Vector3 dir = cam.transform.forward;

        // ยิงตาม AimRaycast ถ้ามี
        if (Physics.Raycast(cam.transform.position,
                cam.transform.forward,
                out RaycastHit hit,
                100f))
        {
            dir = (hit.point - transform.position).normalized;
        }

        Launch(dir);
    }
}
