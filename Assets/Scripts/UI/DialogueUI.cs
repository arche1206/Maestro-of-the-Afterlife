using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject nextIcon;

    private string[] lines;
    private int index;

    public bool IsDialogueOpen { get; private set; }

    public event Action OnDialogueFinished;

    private Coroutine typingCoroutine;
    private Coroutine blinkCoroutine;

    private bool isTyping;
    private string currentLine;

    void Awake()
    {
        Instance = this;

        panel.SetActive(false);

        if (nextIcon != null)
            nextIcon.SetActive(false);

        IsDialogueOpen = false;
    }

    void Update()
    {
        if (!IsDialogueOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isTyping)
            {
                FinishTyping();
            }
            else
            {
                NextLine();
            }
        }
    }

    public void StartDialogue(string npcName, string[] dialogue)
    {
        lines = dialogue;
        index = 0;

        IsDialogueOpen = true;

        panel.SetActive(true);

        nameText.text = npcName;

        if (nextIcon != null)
            nextIcon.SetActive(false);

        StartTyping(lines[index]);
    }

    void StartTyping(string line)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        if (nextIcon != null)
            nextIcon.SetActive(false);

        typingCoroutine = StartCoroutine(TypeText(line));
    }

    IEnumerator TypeText(string line)
    {
        isTyping = true;
        currentLine = line;

        dialogueText.text = "";

        foreach (char c in line)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.03f);
        }

        isTyping = false;

        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());
    }

    IEnumerator BlinkNextIcon()
    {
        while (true)
        {
            nextIcon.SetActive(!nextIcon.activeSelf);
            yield return new WaitForSeconds(0.45f);
        }
    }

    void FinishTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.text = currentLine;
        isTyping = false;

        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        if (nextIcon != null)
            blinkCoroutine = StartCoroutine(BlinkNextIcon());
    }

    void NextLine()
    {
        index++;

        if (index >= lines.Length)
        {
            Hide();
            return;
        }

        StartTyping(lines[index]);
    }

    public void Hide()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        IsDialogueOpen = false;
        isTyping = false;

        if (nextIcon != null)
            nextIcon.SetActive(false);

        panel.SetActive(false);

        OnDialogueFinished?.Invoke();
    }
}