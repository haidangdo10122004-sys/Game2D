using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float damageExplosion = 20f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        Enemy enemy = collision.GetComponent<Enemy>();
        if (collision.CompareTag("Player"))
        {
            player.TakeDamage(damageExplosion);
        }
        if (collision.CompareTag("Enemy"))
        {
            enemy.TakeDamage(damageExplosion);
        }
    }

    public void DestroyExplosion()
    {
        Destroy(gameObject);
    }

}
