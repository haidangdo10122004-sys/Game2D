using UnityEngine;

[CreateAssetMenu(fileName = "EnemySpawnerData", menuName = "Game/EnemySpawnerData")]
public class EnemySpawnerData : ScriptableObject
{
    [Header("Enemy List")]
    public SpawnChance[] enemySpawner;

    [Header("Wave Settings")]
    public int enemyCount;     //  số lượng enemy trong wave
    public float spawnRate;    //  thời gian spawn mỗi con

    [Header("Optional")]
    public float delayAfterWave = 2f; //  nghỉ giữa wave (optional)
}