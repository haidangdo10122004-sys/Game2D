using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    public float moveSpeed = 25f;
    public float lifeTime = 2f;

    private float damage;

    private float timer;

    void OnEnable()
    {
        timer = lifeTime; // reset thời gian mỗi lần dùng lại
    }

    void Update()
    {
        MoveBullet();

        // đếm thời gian sống
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            DisableBullet();
        }
    }

    void MoveBullet()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
    }

    // nhận damage từ player
    public void SetDamage(float dmg)
    {
        damage = dmg;
    }

    void DisableBullet()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            // ❌ Destroy(gameObject);
            // ✅ trả về pool
            DisableBullet();
        }
    }
}