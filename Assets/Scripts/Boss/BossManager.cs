using UnityEngine;
using System.Collections;

public class BossManager : MonoBehaviour
{
    public GameObject attackTilePrefab;
    public Transform[] attackPoints;

    public float minPatternInterval = 20f;
    public float maxPatternInterval = 30f;

    public int minAttackTiles = 1;
    public int maxAttackTiles = 3;

    public GameObject[] enemyPrefabs;
    public Transform[] enemySpawnPoints;

    public float minSummonInterval = 15f;
    public float maxSummonInterval = 25f;

    public int minSummonAmount = 2;
    public int maxSummonAmount = 4;

    private bool isPatternRunning = false;

    void Start()
    {
        StartCoroutine(TilePatternLoop());
        StartCoroutine(SummonPatternLoop());
    }

    IEnumerator TilePatternLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minPatternInterval, maxPatternInterval);
            yield return new WaitForSeconds(waitTime);

            if (!isPatternRunning)
                StartCoroutine(AttackPattern());
        }
    }

    IEnumerator AttackPattern()
    {
        isPatternRunning = true;

        if (attackTilePrefab != null && attackPoints != null && attackPoints.Length == 9)
        {
            int attackCount = Random.Range(minAttackTiles, maxAttackTiles + 1);

            int[] selectedPoints = new int[9];

            for (int i = 0; i < selectedPoints.Length; i++)
                selectedPoints[i] = i;

            for (int i = 0; i < selectedPoints.Length; i++)
            {
                int randomIndex = Random.Range(i, selectedPoints.Length);

                int temp = selectedPoints[i];
                selectedPoints[i] = selectedPoints[randomIndex];
                selectedPoints[randomIndex] = temp;
            }

            for (int i = 0; i < attackCount; i++)
            {
                Instantiate(
                    attackTilePrefab,
                    attackPoints[selectedPoints[i]].position,
                    Quaternion.identity
                );
            }
        }

        yield return new WaitForSeconds(1.2f);

        isPatternRunning = false;
    }

    IEnumerator SummonPatternLoop()
    {
        while (true)
        {
            float waitTime = Random.Range(minSummonInterval, maxSummonInterval);
            yield return new WaitForSeconds(waitTime);

            SummonEnemies();
        }
    }

    void SummonEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
            return;

        if (enemySpawnPoints == null || enemySpawnPoints.Length == 0)
            return;

        int summonAmount = Random.Range(
            minSummonAmount,
            maxSummonAmount + 1
        );

        for (int i = 0; i < summonAmount; i++)
        {
            int enemyIndex = Random.Range(0, enemyPrefabs.Length);
            int spawnIndex = Random.Range(0, enemySpawnPoints.Length);

            if (enemyPrefabs[enemyIndex] == null)
                continue;

            Instantiate(
                enemyPrefabs[enemyIndex],
                enemySpawnPoints[spawnIndex].position,
                Quaternion.identity
            );
        }
    }
}