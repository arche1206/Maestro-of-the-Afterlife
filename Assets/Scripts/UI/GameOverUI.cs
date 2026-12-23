using UnityEngine;

// 플레이어가 죽거나 보스의 악보가 완성되면 게임 오버 화면을 띄운다.
// StageTimer처럼 PlayerHUD 프리팹에 붙어 있어서 모든 스테이지에서 동작한다.
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance;

    [SerializeField] private GameObject panel;

    private bool isOpen;

    void Awake()
    {
        Instance = this;

        panel.SetActive(false);

        // 이전 씬이 멈춘 채로 끝났어도 새 씬은 항상 정상 속도로 시작한다.
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.F))
            GameManager.ReturnToLobby();
    }

    public void Show()
    {
        // 이미 게임 오버나 클리어 화면이 떠서 게임이 멈춘 상태다.
        if (Time.timeScale == 0f)
            return;

        isOpen = true;

        panel.SetActive(true);

        // 보스 체력바는 다른 캔버스에 있어서, 게임 오버 화면이 그 위에 오도록 올린다.
        GetComponent<Canvas>().sortingOrder = 100;

        Time.timeScale = 0f;

        RankingUI.ShowInGameOver();
    }
}
