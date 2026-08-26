using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int playerHP = 10;
    public int playerMaxHP = 10;

    public GameObject gameOverPanel;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetPlayerHP(int hp)
    {
        playerHP = Mathf.Clamp(hp, 0, playerMaxHP);
    }

    public int GetPlayerHP()
    {
        return playerHP;
    }

    public void SetMaxHP(int maxHp)
    {
        playerMaxHP = maxHp;

        if (playerHP > playerMaxHP)
            playerHP = playerMaxHP;
    }

    public void HealPlayer(int amount)
    {
        playerHP += amount;

        if (playerHP > playerMaxHP)
            playerHP = playerMaxHP;
    }

    public void GameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        playerHP = playerMaxHP;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}