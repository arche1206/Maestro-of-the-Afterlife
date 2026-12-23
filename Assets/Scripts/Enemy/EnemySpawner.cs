using System;
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    public class SpawnEnemyData
    {
        public GameObject enemyPrefab;
        public int spawnAmount = 1;
    }

    [Serializable]
    public class SpawnWave
    {
        public float interval = 2f;
        public SpawnEnemyData[] enemies;
    }

    public SpawnWave[] waves;

    public bool IsSpawnFinished { get; private set; }

    private StageManager stageManager;

    private void Start()
    {
        IsSpawnFinished = false;
        stageManager = FindFirstObjectByType<StageManager>();

        if (stageManager != null)
        {
            stageManager.AddPlannedEnemies(CountEnemies());
        }

        StartCoroutine(SpawnWaves());
    }

    // 모든 웨이브를 합쳐서 이 스포너에서 나올 몬스터 수
    private int CountEnemies()
    {
        int count = 0;

        if (waves == null)
            return count;

        foreach (SpawnWave wave in waves)
        {
            if (wave == null || wave.enemies == null)
                continue;

            foreach (SpawnEnemyData enemyData in wave.enemies)
            {
                if (enemyData != null && enemyData.enemyPrefab != null)
                    count += enemyData.spawnAmount;
            }
        }

        return count;
    }

    private IEnumerator SpawnWaves()
    {
        if (waves == null || waves.Length == 0)
        {
            IsSpawnFinished = true;
            yield break;
        }

        for (int i = 0; i < waves.Length; i++)
        {
            SpawnWave wave = waves[i];

            if (wave == null)
                continue;

            if (wave.enemies != null)
            {
                for (int j = 0; j < wave.enemies.Length; j++)
                {
                    SpawnEnemyData enemyData = wave.enemies[j];

                    if (enemyData == null || enemyData.enemyPrefab == null)
                        continue;

                    for (int k = 0; k < enemyData.spawnAmount; k++)
                    {
                        SpawnEnemy(enemyData.enemyPrefab);
                    }
                }
            }

            if (i < waves.Length - 1)
            {
                yield return new WaitForSeconds(wave.interval);
            }
        }

        IsSpawnFinished = true;
    }

    private void SpawnEnemy(GameObject enemyPrefab)
    {
        Vector2 spawnOffset = UnityEngine.Random.insideUnitCircle * 1.5f;

        Vector3 spawnPosition =
            transform.position +
            new Vector3(spawnOffset.x, spawnOffset.y, 0f);

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        if (stageManager != null)
        {
            stageManager.RegisterEnemy();
        }
    }
}