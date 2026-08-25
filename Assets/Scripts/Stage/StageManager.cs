using UnityEngine;

public class StageManager : MonoBehaviour
{
    public EnemySpawner[] spawners;
    public GameObject clearLight;

    private int aliveEnemyCount;
    private bool stageCompleted;

    public void RegisterEnemy()
    {
        aliveEnemyCount++;
    }

    public void EnemyDied()
    {
        aliveEnemyCount--;

        if (aliveEnemyCount < 0)
            aliveEnemyCount = 0;

        CheckStageComplete();
    }

    void Update()
    {
        CheckStageComplete();
    }

    void CheckStageComplete()
    {
        if (stageCompleted)
            return;

        if (!AllSpawnersSpawnFinished())
            return;

        if (aliveEnemyCount > 0)
            return;

        stageCompleted = true;

        if (clearLight != null)
        {
            clearLight.SetActive(true);
        }

        Debug.Log("=== 무대 완료 ===");
    }

    bool AllSpawnersSpawnFinished()
    {
        if (spawners == null || spawners.Length == 0)
            return false;

        foreach (EnemySpawner spawner in spawners)
        {
            if (spawner == null || !spawner.IsSpawnFinished)
                return false;
        }

        return true;
    }
}