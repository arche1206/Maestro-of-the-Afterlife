using System;
using TMPro;
using UnityEngine;

// 1스테이지에 들어간 순간부터 최종 보스를 잡을 때까지의 시간을 잰다.
// PlayerHUD 프리팹에 붙어 있어서 HUD가 있는 모든 씬에서 동작한다.
public class StageTimer : MonoBehaviour
{
    public static StageTimer Instance;

    [Header("Scene")]
    [SerializeField] private string startScene = "Stage1";
    [SerializeField] private string lobbyScene = "Lobby";

    // 이 씬들에서는 타이머가 보이지 않고 시간도 흐르지 않는다.
    [SerializeField] private string[] hiddenScenes = { "Lobby", "TuningRoom" };

    [Header("UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject clearPanel;
    [SerializeField] private TMP_Text clearTimeText;

    // static이라서 씬이 바뀌어도 시간이 이어진다.
    private static double elapsed;

    private bool counting;
    private bool cleared;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        string sceneName = gameObject.scene.name;

        if (sceneName == startScene)
            elapsed = 0;

        counting = Array.IndexOf(hiddenScenes, sceneName) < 0;

        timerText.text = FormatTime(elapsed);
        timerText.gameObject.SetActive(counting);
        clearPanel.SetActive(false);

        if (sceneName == lobbyScene)
            RankingUI.ShowInLobby();
    }

    void Update()
    {
        if (cleared)
        {
            // 랭킹에 이름을 적는 동안에는 F가 글자로 들어가야 해서 로비로 가지 않는다.
            bool typingName = RankingUI.Instance != null && RankingUI.Instance.IsBusy;

            if (Input.GetKeyDown(KeyCode.F) && !typingName)
                GameManager.ReturnToLobby();

            return;
        }

        if (!counting)
            return;

        elapsed += Time.deltaTime;
        timerText.text = FormatTime(elapsed);
    }

    // 최종 보스가 쓰러졌을 때 BossHealth에서 호출한다.
    public void FinishRun()
    {
        // 게임 오버로 이미 멈췄거나, 씬이 내려가는 중에 불린 거라면 클리어가 아니다.
        if (cleared || Time.timeScale == 0f || !gameObject.scene.isLoaded)
            return;

        cleared = true;

        timerText.gameObject.SetActive(false);

        int clearTime = (int)(elapsed * 100);

        clearPanel.SetActive(true);
        clearTimeText.text = "클리어 시간  " + FormatTime(clearTime);

        // 보스 체력바는 다른 캔버스에 있어서, 클리어 화면이 그 위에 오도록 올린다.
        GetComponent<Canvas>().sortingOrder = 100;

        Time.timeScale = 0f;

        RankingUI.ShowInClear(clearTime);
    }

    static string FormatTime(double time)
    {
        return FormatTime((int)(time * 100));
    }

    // 1/100초 단위의 시간을 분:초.1/100초로 바꾼다. 랭킹에서도 쓴다.
    public static string FormatTime(int time)
    {
        return TwoDigits(time / 6000) + ":" + TwoDigits(time / 100 % 60) + "." + TwoDigits(time % 100);
    }

    // 폰트의 숫자 폭이 제각각이라, 폭을 고정하지 않으면 시간이 흐를 때 글자가 좌우로 흔들린다.
    static string TwoDigits(int value)
    {
        return "<mspace=0.75em>" + value.ToString("00") + "</mspace>";
    }
}
