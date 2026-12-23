using UnityEngine;

public class StageManager : MonoBehaviour
{
    public EnemySpawner[] spawners;
    public GameObject clearLight;
    public GameObject stageExit;

    private int plannedEnemies;
    private int totalSpawnedEnemies;
    private int totalDeadEnemies;
    private bool stageCompleted;

    // 스포너가 시작할 때 앞으로 내보낼 몬스터 수를 알려 준다. 파란 막대를 이 수로 나눠서 채운다.
    public void AddPlannedEnemies(int count)
    {
        plannedEnemies += count;
    }

    public void RegisterEnemy()
    {
        totalSpawnedEnemies++;
    }

    public void EnemyDied()
    {
        totalDeadEnemies++;

        if (totalDeadEnemies > totalSpawnedEnemies)
            totalDeadEnemies = totalSpawnedEnemies;

        if (LevelUpUI.Instance != null && plannedEnemies > 0)
            LevelUpUI.Instance.SetProgress((float)totalDeadEnemies / plannedEnemies);

        CheckStageComplete();
    }

    private void Update()
    {
        if (stageCompleted)
            return;

        CheckStageComplete();
    }

    public void CheckStageComplete()
    {
        if (stageCompleted)
            return;

        if (!AllSpawnersSpawnFinished())
            return;

        if (totalSpawnedEnemies == 0)
            return;

        if (totalDeadEnemies < totalSpawnedEnemies)
            return;

        CompleteStage();
    }

    private void CompleteStage()
    {
        if (stageCompleted)
            return;

        stageCompleted = true;

        if (clearLight != null)
        {
            // 배경과 레이어, 순서, 위치가 모두 같아서 그대로 켜면 가끔 배경 뒤에 그려져 안 보인다.
            if (clearLight.TryGetComponent(out SpriteRenderer lightRenderer))
                lightRenderer.sortingOrder = 1;

            clearLight.SetActive(true);
        }

        if (stageExit != null)
            stageExit.SetActive(true);

        if (LevelUpUI.Instance != null)
            LevelUpUI.Instance.LevelUp();
    }

    private bool AllSpawnersSpawnFinished()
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