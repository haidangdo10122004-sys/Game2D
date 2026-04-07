using System.Collections;
using UnityEngine;

public class WaveEnemy : MonoBehaviour
{
    public EnemySpawnerData[] SpawnerData;
    public Transform player;
    public DropManager dropManager;
    public WaveUI waveUI;

    int currentWave = 0;
    int enemiesAlive = 0;

    bool isSpawning = false; // 🔥 kiểm soát spawn

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }

        
    }

    public void StartSpawnAfterDelay()
    {
        isSpawning = true;
        StartCoroutine(StartWithDelay());
    }

    IEnumerator StartWithDelay()
    {
        yield return new WaitForSeconds(1.5f);

        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (currentWave < SpawnerData.Length && isSpawning)
        {
            Debug.Log("START WAVE: " + currentWave);

           //  Hiện wave (bỏ wave 1 vì đã hiện ở GameManager)
            if (waveUI != null && currentWave > 0)
            {
                waveUI.ShowWave(currentWave + 1);
                yield return new WaitForSeconds(1.5f);
            }

            yield return StartCoroutine(SpawnWave(SpawnerData[currentWave]));

            //  Đợi giết hết enemy hoặc dừng game
            yield return new WaitUntil(() => enemiesAlive <= 0 || !isSpawning);

            Debug.Log("END WAVE: " + currentWave);

            currentWave++;

            yield return new WaitForSeconds(2f);
        }

        //  Nếu vẫn đang chơi → win
        if (isSpawning && GameManager.Instance != null)
        {
            GameManager.Instance.WinGame();
        }
    }

    IEnumerator SpawnWave(EnemySpawnerData wave)
    {
        for (int i = 0; i < wave.enemyCount; i++)
        {
            if (!isSpawning) yield break;

            SpawnEnemy(wave);
            enemiesAlive++;

            yield return new WaitForSeconds(wave.spawnRate);
        }
    }

    void SpawnEnemy(EnemySpawnerData wave)
    {
        if (player == null) return; //  tránh crash

        EnemyData enemyData = GetRandomEnemy(wave);

        if (enemyData == null || enemyData.prefab == null)
        {
            Debug.LogError("EnemyData hoặc prefab bị null!");
            return;
        }

        Vector3 spawnPos = GetSpawnPosition();

        GameObject obj = Instantiate(enemyData.prefab, spawnPos, Quaternion.identity);

        Enemy enemy = obj.GetComponent<Enemy>();

        if (enemy != null)
        {
            //  GÁN TARGET CHO TẤT CẢ ENEMY (fix lỗi di chuyển)
            enemy.SetTarget(player);

            enemy.OnEnemyDead += OnEnemyDead;

            if (dropManager != null)
                enemy.OnEnemyDead += dropManager.HandleEnemyDead;
        }
    }

    void OnEnemyDead(Enemy e)
    {
        enemiesAlive--;

        e.OnEnemyDead -= OnEnemyDead;

        if (dropManager != null)
            e.OnEnemyDead -= dropManager.HandleEnemyDead;

        Debug.Log("Enemy chết, còn lại: " + enemiesAlive);
    }

    Vector3 GetSpawnPosition()
    {
        if (player == null)
        {
            Debug.LogWarning("Player null → không spawn");
            return Vector3.zero;
        }

        Camera cam = Camera.main;

        float height = cam.orthographicSize;
        float width = height * cam.aspect;

        Vector3 spawnPos = Vector3.zero;

        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0:
                spawnPos = new Vector3(Random.Range(-width, width), height + 2f, 0);
                break;

            case 1:
                spawnPos = new Vector3(Random.Range(-width, width), -height - 2f, 0);
                break;

            case 2:
                spawnPos = new Vector3(-width - 2f, Random.Range(-height, height), 0);
                break;

            case 3:
                spawnPos = new Vector3(width + 2f, Random.Range(-height, height), 0);
                break;
        }

        return spawnPos + player.position;
    }

    EnemyData GetRandomEnemy(EnemySpawnerData wave)
    {
        float totalWeight = 0;

        foreach (var e in wave.enemySpawner)
        {
            totalWeight += e.weight;
        }

        float random = Random.Range(0, totalWeight);

        foreach (var e in wave.enemySpawner)
        {
            if (random < e.weight)
                return e.enemy;

            random -= e.weight;
        }

        return wave.enemySpawner[0].enemy;
    }

    // 🔥 GỌI KHI GAME OVER / QUAY MENU
    public void StopSpawn()
    {
        isSpawning = false;
        StopAllCoroutines();
    }
}