using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 스테이지의 몬스터를 잡을 때마다 파란 막대가 차고, 다 잡으면 레벨업해서 능력을 하나 고른다.
// PlayerHUD 프리팹에 붙어 있어서 모든 스테이지에서 동작한다.
public class LevelUpUI : MonoBehaviour
{
    public static LevelUpUI Instance;

    // 레벨업 창에 나올 수 있는 능력. title과 description의 {0} 자리에는 value가 들어간다.
    [Serializable]
    public class Ability
    {
        public AbilityType type;
        public float value;
        public string title;
        [TextArea] public string description;
        public Sprite icon;
    }

    [Serializable]
    public class Card
    {
        public Button button;
        public Image icon;
        public TMP_Text title;
        public TMP_Text description;
    }

    [SerializeField] private Ability[] abilities;

    [Header("Exp Bar")]
    [SerializeField] private GameObject expBar;
    [SerializeField] private Image expFill;
    [SerializeField] private float fillSpeed = 2f;

    // 이 씬들에서는 파란 막대가 보이지 않고 레벨업도 하지 않는다.
    [SerializeField] private string[] hiddenScenes = { "Lobby", "TuningRoom", "Final Stage" };

    [Header("Window")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Card[] cards;
    [SerializeField] private float openDelay = 0.4f;
    [SerializeField] private float cardInterval = 0.12f;

    // 레벨업한 순간부터 능력을 고를 때까지 true다.
    public bool IsLevelingUp { get; private set; }

    private List<Ability> choices = new List<Ability>();

    private float progress;
    private bool canChoose;
    private int normalSortingOrder;

    void Awake()
    {
        Instance = this;

        panel.SetActive(false);
        expFill.fillAmount = 0f;
        expBar.SetActive(Array.IndexOf(hiddenScenes, gameObject.scene.name) < 0);

        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            cards[i].button.onClick.AddListener(() => Choose(index));
        }
    }

    void Update()
    {
        // 레벨업하는 동안에는 게임이 멈춰 있어서 unscaledDeltaTime으로 움직인다.
        expFill.fillAmount = Mathf.MoveTowards(expFill.fillAmount, progress, fillSpeed * Time.unscaledDeltaTime);

        // 마우스로 누르는 대신 1, 2, 3 키로도 고를 수 있다.
        for (int i = 0; i < choices.Count; i++)
        {
            if (canChoose && Input.GetKeyDown(KeyCode.Alpha1 + i))
                Choose(i);
        }
    }

    // 0이면 빈 막대, 1이면 꽉 찬 막대다. 몬스터가 죽을 때마다 StageManager에서 호출한다.
    public void SetProgress(float ratio)
    {
        progress = ratio;
    }

    // 스테이지의 몬스터를 모두 잡았을 때 StageManager에서 호출한다.
    public void LevelUp()
    {
        if (!expBar.activeSelf)
            return;

        progress = 1f;

        PickChoices();

        // 더 고를 능력이 없으면 창을 띄우지 않는다.
        if (choices.Count == 0)
            return;

        IsLevelingUp = true;
        StartCoroutine(OpenWindow());
    }

    // 고를 수 있는 능력 중에서 카드 수만큼 겹치지 않게 뽑는다.
    void PickChoices()
    {
        List<Ability> pool = new List<Ability>();

        foreach (Ability ability in abilities)
        {
            if (PlayerAbilities.Current.CanPick(ability.type))
                pool.Add(ability);
        }

        choices.Clear();

        while (choices.Count < cards.Length && pool.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, pool.Count);

            choices.Add(pool[index]);
            pool.RemoveAt(index);
        }
    }

    IEnumerator OpenWindow()
    {
        // 같은 순간에 플레이어가 죽었을 수도 있으니, 이번 프레임의 일이 모두 끝난 뒤에 확인한다.
        yield return new WaitForEndOfFrame();

        // 이미 게임 오버 화면이 떠서 게임이 멈춘 상태다.
        if (Time.timeScale == 0f)
            yield break;

        // 게임이 멈추면 StageTimer의 시간도 같이 멈춘다.
        Time.timeScale = 0f;

        // 파란 막대가 끝까지 차는 모습을 잠깐 보여 준 다음 창을 띄운다.
        yield return new WaitForSecondsRealtime(openDelay);

        foreach (Card card in cards)
            card.button.gameObject.SetActive(false);

        // 다른 캔버스에 있는 안내문이나 체력 바보다 앞에 오게 한다.
        Canvas canvas = GetComponent<Canvas>();
        normalSortingOrder = canvas.sortingOrder;
        canvas.sortingOrder = 100;

        panel.SetActive(true);

        for (int i = 0; i < choices.Count; i++)
        {
            ShowCard(cards[i], choices[i]);

            yield return new WaitForSecondsRealtime(cardInterval);
        }

        // 카드가 다 나온 뒤부터 고를 수 있다. 공격하느라 누르던 클릭으로 바로 골라지는 것을 막는다.
        canChoose = true;
    }

    void ShowCard(Card card, Ability ability)
    {
        string value = ability.value.ToString();

        card.icon.sprite = ability.icon;
        card.title.text = ability.title.Replace("{0}", value);
        card.description.text = ability.description.Replace("{0}", value);

        card.button.gameObject.SetActive(true);
    }

    void Choose(int index)
    {
        if (!canChoose)
            return;

        canChoose = false;
        IsLevelingUp = false;

        PlayerAbilities.Current.Add(choices[index].type, choices[index].value);

        PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.RefreshMaxHp();

        progress = 0f;
        expFill.fillAmount = 0f;

        panel.SetActive(false);
        GetComponent<Canvas>().sortingOrder = normalSortingOrder;

        Time.timeScale = 1f;
    }
}
