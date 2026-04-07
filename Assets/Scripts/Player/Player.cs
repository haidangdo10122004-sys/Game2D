using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Data")]
    public PlayerData dataPlayer;

    [Header("HP")]
    public float currentHp;

    [Header("EXP")]
    public float currentExp = 0;
    public float maxExp = 100;
    public int level = 1;

    [Header("Combat")]
    public float damage = 10f;
    // Events
    public event Action<float, float> OnHpChanged;
    public event Action<float, float> OnExpChanged;
    public event Action<int> OnLevelUp;
    public event Action OnPlayerDead;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Animator animator;

    private PlayerInputHandler inputHandler;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        inputHandler = GetComponent<PlayerInputHandler>();
    }

    private void Start()
    {
        currentHp = dataPlayer.maxHp;

        OnHpChanged?.Invoke(currentHp, dataPlayer.maxHp);
        OnExpChanged?.Invoke(currentExp, maxExp);
    }

    private void Update()
    {
        moveInput = inputHandler.MoveInput;
        
        Flip();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    // ================= Movement =================

    public void MovePlayer()
    {
        Vector2 direction = moveInput;

        Vector2 movement = direction * dataPlayer.moveSpeed * Time.fixedDeltaTime;

        Vector2 newPosition = rb.position + movement;

        rb.MovePosition(newPosition);
    }

    private void Flip()
    {
        if (moveInput.x == 0) return;

        spriteRenderer.flipX = moveInput.x < 0;
    }

    void UpdateAnimation()
    {
        animator.SetBool("isRun", moveInput.magnitude > 0);
    }

    // ================= HP =================

    public void TakeDamage(float damage)
    {
        if (currentHp <= 0) return;

        currentHp = Mathf.Clamp(currentHp - damage, 0, dataPlayer.maxHp);

        Debug.Log("HP còn: " + currentHp);

        OnHpChanged?.Invoke(currentHp, dataPlayer.maxHp);

        if (currentHp <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHp = Mathf.Clamp(currentHp + amount, 0, dataPlayer.maxHp);

        OnHpChanged?.Invoke(currentHp, dataPlayer.maxHp);
    }

    // ================= EXP =================

    public void AddExp(float amount)
    {
        currentExp += amount;

        while (currentExp >= maxExp)
        {
            currentExp -= maxExp;
            LevelUp();
        }

        OnExpChanged?.Invoke(currentExp, maxExp);
    }

    void LevelUp()
    {
        level++;
        maxExp *= 1.5f;

        Debug.Log("Level Up! Level: " + level);

        OnLevelUp?.Invoke(level);
        // 👉 GỌI UPGRADE UI
        UpgradeManager.Instance.ShowUpgrade(this);
    }

    // ================= DIE =================

    private void Die()
    {
        Debug.Log("Player chết");

        OnPlayerDead?.Invoke();

        // Xoá Player khỏi scene
        Destroy(gameObject);
        
    }
}