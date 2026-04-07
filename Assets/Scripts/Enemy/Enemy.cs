using UnityEngine;
using System;

public abstract class Enemy : MonoBehaviour
{
    [Header("Data")]
    public EnemyData data;

    protected float currentHp;
    protected Player player;
    protected Transform target;

    public HpBarUI hpBarUI;

    public event Action<Enemy> OnEnemyDead; //  event

    public void SetTarget(Transform t)
    {
        target = t;
        
    }
    protected virtual void Start()
    {
        player = FindFirstObjectByType<Player>();

        if (data == null)
        {
            Debug.LogError(name + " chưa gán EnemyData!");
            return;
        }

        currentHp = data.maxHp;

        hpBarUI = GetComponentInChildren<HpBarUI>(true); // 👈 fix mạnh

        if (hpBarUI == null)
        {
            Debug.LogError("Không tìm thấy HpBarUI trong: " + gameObject.name);
        }
        else
        {
            UpdateHpBar();
        }
    }

    protected virtual void FixedUpdate()
    {
        Move();
    }

    protected virtual void Move()
    {
        MoveToPlayer();
    }

    protected void MoveToPlayer()
    {
        Transform targetTransform = null;

        if (target != null)
        {
            targetTransform = target;
        }
        else if (player != null)
        {
            targetTransform = player.transform;
        }

        if (targetTransform == null || data == null)
        {
            return;
        }

        Flip(targetTransform.position.x);
        Vector2 newPosition = Vector2.MoveTowards(
            transform.position,
            targetTransform.position,
            data.moveSpeed * Time.fixedDeltaTime
        );

        transform.position = newPosition;
    }

    public virtual void TakeDamage(float damage)
    {
        currentHp -= damage;
        UpdateHpBar();
        if (currentHp <= 0)
        {
            Die();
        }
    }

    private void UpdateHpBar()
    {
        if (hpBarUI != null)
        {
            hpBarUI.fill.fillAmount = currentHp / data.maxHp;
        }
    }

    protected virtual void Die()
    {
        OnEnemyDead?.Invoke(this); 
        Destroy(gameObject);
    }

    // Hàm Flip hướng enemy về bên trái hoặc phải dựa trên tọa độ X của mục tiêu
    protected void Flip(float targetX)
    {
        // Tính hướng theo tọa độ X
        float direction = targetX - transform.position.x;

        if (direction < 0)
        {
            // Mục tiêu ở bên trái → lật enemy sang trái
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            // Mục tiêu ở bên phải → lật enemy sang phải
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }
}