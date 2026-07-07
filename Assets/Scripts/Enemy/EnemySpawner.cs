using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject meleeEnemyPrefab;
    public GameObject rangedEnemyPrefab;

    public float spawnInterval = 2f;

    [Range(0f, 1f)]
    public float rangedSpawnChance = 0.3f;   // 30%

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        GameObject enemy;

        if (Random.value < rangedSpawnChance)
        {
            enemy = rangedEnemyPrefab;
        }
        else
        {
            enemy = meleeEnemyPrefab;
        }

        Instantiate(enemy, transform.position, Quaternion.identity);
    }
}