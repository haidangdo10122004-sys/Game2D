using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 7f;
    public float damageBullet = 10f;

    private Vector3 direction;

    // 🔥 THÊM MỚI
    private Transform target;
    private bool isTracking = false;

    // ================= NORMAL =================
    public void Init(Vector3 dir)
    {
        direction = dir.normalized;
        isTracking = false;

        Destroy(gameObject, 5f); // auto hủy
    }

    // ================= TRACKING =================
    public void InitTracking(Vector3 dir, Transform player)
    {
        direction = dir.normalized;
        target = player;
        isTracking = true;

        Destroy(gameObject, 5f); // auto hủy
    }

    void Update()
    {
        // 🔥 nếu tracking thì đuổi player
        if (isTracking && target != null)
        {
            Vector3 newDir = (target.position - transform.position).normalized;

            // 👇 xoay từ từ (mượt)
            direction = Vector3.Lerp(direction, newDir, 0.05f);
        }

        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                player.TakeDamage(damageBullet);
            }

            Destroy(gameObject);
        }
    }
}