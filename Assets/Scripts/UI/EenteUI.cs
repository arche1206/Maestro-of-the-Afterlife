using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventUI : MonoBehaviour
{
    public static EventUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text eventText;

    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    void Awake()
    {
        Instance = this;

        panel.SetActive(false);

        yesButton.onClick.AddListener(OnYesClicked);
        noButton.onClick.AddListener(OnNoClicked);
    }

    public void Show(string title, string text)
    {
        titleText.text = title;
        eventText.text = text;

        panel.SetActive(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    void OnYesClicked()
    {
        Hide();
    }

    void OnNoClicked()
    {
        Hide();
    }
}