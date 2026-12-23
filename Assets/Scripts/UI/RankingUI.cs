using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

// 화면 오른쪽에 뜨는 온라인 랭킹.
// 로비와 게임 오버 화면에서는 순위만 보여 주고, 클리어 화면에서는 이름을 적어 기록을 올릴 수 있다.
// Firebase 주소는 Assets/Resources의 RankingUI 프리팹에 넣는다.
public class RankingUI : MonoBehaviour
{
    public static RankingUI Instance;

    private const string NameKey = "RankingName";

    [Header("Firebase")]
    [SerializeField] private string databaseUrl = "";

    // 기록을 올린 뒤에는 이만큼 받아 와서 내 순위를 찾는다.
    [SerializeField] private int searchCount = 100;

    [Header("UI")]
    [SerializeField] private int shownCount = 10;
    [SerializeField] private TMP_Text rankText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private NameInput nameInput;

    private int clearTime;
    private string playerName;
    private bool uploading;
    private bool registered;

    // 이름을 적거나 기록을 올리는 동안에는 F를 눌러도 로비로 가지 않게, StageTimer가 확인한다.
    public bool IsBusy
    {
        get { return uploading || nameInput.IsTyping; }
    }

    public static void ShowInLobby()
    {
        // 로비에서는 대화창보다 뒤에 오게 한다.
        Create().GetComponent<Canvas>().sortingOrder = -1;
    }

    public static void ShowInGameOver()
    {
        Create();
    }

    // time은 1/100초 단위다.
    public static void ShowInClear(int time)
    {
        RankingUI ranking = Create();

        ranking.clearTime = time;
        ranking.nameInput.gameObject.SetActive(true);
    }

    static RankingUI Create()
    {
        return Instantiate(Resources.Load<RankingUI>("RankingUI"));
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (string.IsNullOrWhiteSpace(databaseUrl))
        {
            messageText.text = "Firebase 주소를 넣어 주세요";
            nameInput.gameObject.SetActive(false);
            return;
        }

        // 지난번에 쓴 이름을 미리 채워 둔다.
        nameInput.SetText(PlayerPrefs.GetString(NameKey, ""));
        nameInput.Submitted += Register;

        StartCoroutine(Load());
    }

    // 이름 칸에서 Enter를 누르면 불린다.
    void Register(string submittedName)
    {
        playerName = submittedName;
        nameInput.enabled = false;

        // 받아 오던 목록은 버린다. 등록이 끝나면 내 기록까지 들어간 목록을 새로 받아 온다.
        StopAllCoroutines();
        StartCoroutine(Upload());
    }

    IEnumerator Upload()
    {
        uploading = true;
        messageText.text = "등록하는 중...";

        FirebaseRanking.Record record = new FirebaseRanking.Record();
        record.name = playerName;
        record.time = clearTime;

        bool success = false;

        yield return FirebaseRanking.Upload(databaseUrl, record, result => success = result);

        uploading = false;

        if (!success)
        {
            messageText.text = "등록하지 못했어요. 다시 해 주세요";
            nameInput.enabled = true;
            yield break;
        }

        registered = true;
        nameInput.gameObject.SetActive(false);

        PlayerPrefs.SetString(NameKey, playerName);
        PlayerPrefs.Save();

        yield return Load();
    }

    IEnumerator Load()
    {
        messageText.text = "불러오는 중...";

        List<FirebaseRanking.Record> records = null;

        yield return FirebaseRanking.Download(databaseUrl, registered ? searchCount : shownCount, result => records = result);

        if (records == null)
        {
            messageText.text = registered ? "등록했지만 순위를 못 불러왔어요" : "랭킹을 불러오지 못했어요";
            yield break;
        }

        ShowRecords(records);
    }

    void ShowRecords(List<FirebaseRanking.Record> records)
    {
        StringBuilder ranks = new StringBuilder();
        StringBuilder names = new StringBuilder();
        StringBuilder times = new StringBuilder();

        int myRank = 0;

        for (int i = 0; i < records.Count; i++)
        {
            string recordName = NameInput.RemoveBadCharacters(records[i].name, nameText.font);

            bool isMine = registered && myRank == 0 && records[i].time == clearTime && recordName == playerName;

            if (isMine)
                myRank = i + 1;

            if (i >= shownCount)
                continue;

            // 방금 올린 내 기록은 금색으로 보여 준다.
            string color = isMine ? "<color=#FFD24A>" : "<color=#FFF2D8>";

            ranks.Append(color).Append(i + 1).Append("</color>\n");
            names.Append(color).Append(recordName).Append("</color>\n");
            times.Append(color).Append(StageTimer.FormatTime(records[i].time)).Append("</color>\n");
        }

        rankText.text = ranks.ToString();
        nameText.text = names.ToString();
        timeText.text = times.ToString();

        if (myRank > 0)
            messageText.text = "내 순위 " + myRank + "위";
        else if (registered)
            messageText.text = "등록했어요! 아직 " + searchCount + "위 밖이에요";
        else if (records.Count == 0)
            messageText.text = "아직 기록이 없어요";
        else
            messageText.text = "";
    }
}
