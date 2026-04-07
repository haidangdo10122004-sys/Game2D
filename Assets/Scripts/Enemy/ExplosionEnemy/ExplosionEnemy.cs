using UnityEngine;

public class ExplosionEnemy : Enemy
{
    private void CreateExplosion()
    {
        if(data.explosionPrefab != null)
        {
            Instantiate(data.explosionPrefab, transform.position, Quaternion.identity);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                Die();
            }
        }
    }

    protected override void Die()
    {
        
        CreateExplosion();
        base.Die();
    }
}
