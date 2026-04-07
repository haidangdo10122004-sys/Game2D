using UnityEngine;

public class EnergyEnemy : Enemy
{
    private float lastAttackTime;

    public Transform firePos;
    public GameObject bulletPrefab;

    
    private void Update()
    {
        if (player == null || data == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        // 👇 dùng attackRange thay vì damage
        if (distance <= data.damage)
        {
            TryAttack();
        }
    }

    void TryAttack()
    {
        if (Time.time - lastAttackTime >= data.attackCooldown)
        {
            Shoot();
            lastAttackTime = Time.time;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePos == null || player == null) return;

        Vector3 dir = (target.position - firePos.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, firePos.position, Quaternion.identity);

        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();

        if (enemyBullet != null)
        {
            enemyBullet.Init(dir);
        }
    }
}