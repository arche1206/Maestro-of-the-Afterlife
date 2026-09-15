using UnityEngine;

public class ScoreFragmentSpawner : MonoBehaviour
{
    public GameObject scoreFragmentPrefab;

    public Transform[] spawnPoints;

    public float spawnInterval = 5f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnScoreFragment();
            timer = 0f;
        }
    }

    void SpawnScoreFragment()
    {
        if (scoreFragmentPrefab == null)
            return;

        if (spawnPoints == null || spawnPoints.Length == 0)
            return;

        int index = Random.Range(0, spawnPoints.Length);

        Instantiate(
            scoreFragmentPrefab,
            spawnPoints[index].position,
            Quaternion.identity
        );
    }
}