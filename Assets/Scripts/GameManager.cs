using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int playerHP = 10;
    public int playerMaxHP = 10;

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

    // 게임 오버나 클리어 화면에서 로비로 돌아갈 때 쓴다.
    // 스테이지 씬을 바로 실행하면 GameManager가 없어서 static으로 둔다.
    public static void ReturnToLobby()
    {
        Time.timeScale = 1f;

        if (Instance != null)
            Instance.playerHP = Instance.playerMaxHP;

        SceneManager.LoadScene("Lobby");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        playerHP = playerMaxHP;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}