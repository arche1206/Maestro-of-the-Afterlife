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
        playerHP = Mathf.Clamp(hp, 0, GetMaxHP());
    }

    public int GetPlayerHP()
    {
        return playerHP;
    }

    // 레벨업에서 고른 능력으로 늘어난 만큼을 더한 최대 체력. playerMaxHP는 처음 값 그대로 둔다.
    public int GetMaxHP()
    {
        return PlayerAbilities.Current.GetMaxHp(playerMaxHP);
    }

    public void SetMaxHP(int maxHp)
    {
        playerMaxHP = maxHp;

        if (playerHP > GetMaxHP())
            playerHP = GetMaxHP();
    }

    public void HealPlayer(int amount)
    {
        playerHP += amount;

        if (playerHP > GetMaxHP())
            playerHP = GetMaxHP();
    }

    // 게임 오버나 클리어 화면에서 로비로 돌아갈 때 쓴다.
    // 스테이지 씬을 바로 실행하면 GameManager가 없어서 static으로 둔다.
    public static void ReturnToLobby()
    {
        Time.timeScale = 1f;

        // 레벨업으로 고른 능력은 한 판 동안만 이어진다.
        PlayerAbilities.Reset();

        if (Instance != null)
            Instance.playerHP = Instance.playerMaxHP;

        SceneManager.LoadScene("Lobby");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        playerHP = GetMaxHP();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}