using System;
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    public class SpawnWave
    {
        [Range(0f, 1f)]
        public float spawnChance = 0.3f;

        public int spawnAmount = 1;

        public float interval = 2f;
    }

    public GameObject meleeEnemyPrefab;
    public GameObject rangedEnemyPrefab;

    public SpawnWave[] waves;

    public bool IsSpawnFinished { get; private set; }

    private StageManager stageManager;

    void Start()
    {
        stageManager = FindFirstObjectByType<StageManager>();
        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        IsSpawnFinished = false;

        for (int i = 0; i < waves.Length; i++)
        {
            SpawnWave wave = waves[i];

            for (int j = 0; j < wave.spawnAmount; j++)
            {
                SpawnEnemy(wave.spawnChance);
            }

            if (i < waves.Length - 1)
            {
                yield return new WaitForSeconds(wave.interval);
            }
        }

        IsSpawnFinished = true;
    }

    void SpawnEnemy(float spawnChance)
    {
        GameObject enemy;

        if (UnityEngine.Random.value < spawnChance)
        {
            enemy = rangedEnemyPrefab;
        }
        else
        {
            enemy = meleeEnemyPrefab;
        }

        if (enemy != null)
        {
            Vector2 spawnOffset = UnityEngine.Random.insideUnitCircle * 1.5f;
            Vector3 spawnPosition = transform.position + new Vector3(spawnOffset.x, spawnOffset.y, 0f);

            Instantiate(enemy, spawnPosition, Quaternion.identity);

            if (stageManager != null)
            {
                stageManager.RegisterEnemy();
            }
        }
    }
}