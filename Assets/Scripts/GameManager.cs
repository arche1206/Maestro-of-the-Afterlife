using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public EnemySpawner spawner;

    public GameObject bossPrefab;
    public Transform bossSpawnPoint;

    public float bossSpawnTime = 30f;

    public GameObject bossWarning;

    public GameObject gameOverPanel;
    public GameObject gameClearPanel;

    bool bossSpawned = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            return;
        }

        if (bossSpawned) return;

        bossSpawnTime -= Time.deltaTime;

        if (bossSpawnTime <= 0)
        {
            bossSpawned = true;
            StartCoroutine(BossSequence());
        }
    }

    IEnumerator BossSequence()
    {
        spawner.CancelInvoke();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }

        bossWarning.SetActive(true);

        yield return new WaitForSeconds(2f);

        bossWarning.SetActive(false);

        Instantiate(
            bossPrefab,
            bossSpawnPoint.position,
            Quaternion.identity);
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GameClear()
    {
        gameClearPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}