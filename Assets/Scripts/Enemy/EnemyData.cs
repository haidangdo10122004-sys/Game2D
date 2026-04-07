using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Game/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Prefab")]
    public GameObject prefab;

    [Header("Stats")]
    public float maxHp;
    public float moveSpeed;
    public float healAmount;

    [Header("Attack")]
    public float damage;
    public float attackCooldown;

    [Header("Drop System")]
    public DropItem[] drops; 

    [Header("Effect")]
    public GameObject explosionPrefab;
}