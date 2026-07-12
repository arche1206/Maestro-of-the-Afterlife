using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text textUI;

    private string[] lines;
    private int index;

    public bool IsDialogueOpen { get; private set; }

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        IsDialogueOpen = false;
    }

    void Update()
    {
        if (!IsDialogueOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextLine();
        }
    }

    public void StartDialogue(string[] dialogue)
    {
        lines = dialogue;
        index = 0;

        IsDialogueOpen = true;
        panel.SetActive(true);

        textUI.text = lines[index];
    }

    void NextLine()
    {
        index++;

        if (index >= lines.Length)
        {
            Hide();
            return;
        }

        textUI.text = lines[index];
    }

    public void Hide()
    {
        IsDialogueOpen = false;
        panel.SetActive(false);
    }
}