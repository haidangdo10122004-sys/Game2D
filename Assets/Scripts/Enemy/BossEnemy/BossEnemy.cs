using System.Collections;
using UnityEngine;

public class BossEnemy : Enemy
{
    [Header("Boss Settings")]
    public Transform firePos;
    public GameObject bulletPrefab;
    public GameObject miniPrefab;
    public GameObject usbPrefab;

    public float attackCooldown = 2f;
    private float currentAngle = 0f;

    public float keepDistance = 5f;
    public float moveSpeedBoss = 2f;



    private int phase = 1;

    protected override void Start()
    {
        base.Start(); // 👈 QUAN TRỌNG

        StartCoroutine(AttackLoop());
        StartCoroutine(HealLoop());
        StartCoroutine(CreateLoop());
    }

    // 🔥 override movement của Enemy
    protected override void Move()
    {
        
        MoveAroundPlayer();
        
    }

    void MoveAroundPlayer()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        Vector3 dir = (transform.position - player.transform.position).normalized;

        if (distance < keepDistance)
        {
            transform.position += dir * moveSpeedBoss * Time.fixedDeltaTime;
        }
        else
        {
            transform.position -= dir * moveSpeedBoss * Time.fixedDeltaTime;
        }
    }

   protected override void FixedUpdate()
    {
        UpdatePhase();
        base.FixedUpdate();
    }
    protected override void Die()
    {
        base.Die();
        Instantiate(usbPrefab, transform.position, Quaternion.identity);
    }

    void UpdatePhase()
    {
        float hpPercent = currentHp / data.maxHp;

        if (hpPercent <= 0.3f)
            phase = 3;
        else if (hpPercent <= 0.6f)
            phase = 2;
        else
            phase = 1;
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(attackCooldown);
            switch (phase)
            {
                case 1:
                    ShootCircle(10);
                    break;

                case 2:
                    ShootSpiral(12);
                    break;

                case 3:
                    ShootSpiralTracking(14);
                    break;
            }
        }
    }

    IEnumerator HealLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            HealBossEnemy(100f); 
        }
    }

    IEnumerator CreateLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            CreateEnemy(3);
        }
    }
    // ================= ATTACK =================

    void ShootCircle(int bulletCount)
    {
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;

            Vector3 dir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);

            SpawnBullet(dir, false);
        }
    }

    void ShootSpiral(int bulletCount)
    {
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = (currentAngle + i * angleStep) * Mathf.Deg2Rad;

            Vector3 dir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);

            SpawnBullet(dir, false);
        }

        currentAngle += 15f;
    }

    void ShootSpiralTracking(int bulletCount)
    {
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = (currentAngle + i * angleStep) * Mathf.Deg2Rad;

            Vector3 dir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);

            SpawnBullet(dir, true);
        }

        currentAngle += 20f;
    }

    void SpawnBullet(Vector3 dir, bool tracking)
    {
        GameObject bullet = Instantiate(bulletPrefab, firePos.position, Quaternion.identity);

        EnemyBullet b = bullet.GetComponent<EnemyBullet>();

        if (b != null)
        {
            if (tracking)
                b.InitTracking(dir, player.transform);
            else
                b.Init(dir);
        }
    }
    void CreateEnemy(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-2f, 2f),
                Random.Range(-2f, 2f),
                0
            );

            GameObject miniEnemy = Instantiate(miniPrefab, firePos.position + offset, Quaternion.identity);

            Enemy e = miniEnemy.GetComponent<Enemy>();

            if (e != null)
            {
                e.SetTarget(target);
            }
        }
    }
    void HealBossEnemy(float amount)
    {
        currentHp += amount;

        if (currentHp > data.maxHp)
            currentHp = data.maxHp;

        if (hpBarUI != null)
            hpBarUI.fill.fillAmount = currentHp / data.maxHp;

        Debug.Log("Boss hồi máu: " + amount);
    }

   
}