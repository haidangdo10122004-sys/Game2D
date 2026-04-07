using UnityEngine;

public class HealEnemy : Enemy
{
    private float lastAttackTime;
    private Player targetPlayer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetPlayer = collision.GetComponent<Player>();
            TryAttack(); // đánh ngay khi chạm
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TryAttack(); // kiểm tra cooldown
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetPlayer = null;
        }
    }

    void TryAttack()
    {
        if (targetPlayer == null || data == null) return;

        if (Time.time - lastAttackTime >= data.attackCooldown)
        {
            targetPlayer.TakeDamage(data.damage);
            lastAttackTime = Time.time;
        }
    }

    protected override void Die()
    {
        HealPlayer();
        base.Die();
    }

    void HealPlayer()
    {
        Player player = FindFirstObjectByType<Player>();

        if (player != null)
        {
            player.Heal(data.healAmount);
        }
    }
}
