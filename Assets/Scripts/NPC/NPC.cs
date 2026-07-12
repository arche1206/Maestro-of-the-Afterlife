using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField] private string interactionText = "[F] 대화하기";
    [SerializeField] private string npcName = "안내인";

    [TextArea]
    [SerializeField] private string[] dialogue;

    [Header("Event")]
    [SerializeField] private bool useEvent;
    [SerializeField] private string eventTitle = "이벤트";

    [TextArea]
    [SerializeField] private string eventText = "";

    private bool playerInRange;

    private InteractionUI interactionUI;

    void OnEnable()
    {
        if (DialogueUI.Instance != null)
            DialogueUI.Instance.OnDialogueFinished += HandleDialogueFinished;
    }

    void OnDisable()
    {
        if (DialogueUI.Instance != null)
            DialogueUI.Instance.OnDialogueFinished -= HandleDialogueFinished;
    }

    void Start()
    {
        interactionUI = FindObjectOfType<InteractionUI>();
    }

    void Update()
    {
        if (playerInRange &&
            Input.GetKeyDown(KeyCode.F) &&
            !DialogueUI.Instance.IsDialogueOpen)
        {
            DialogueUI.Instance.StartDialogue(npcName, dialogue);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;
        interactionUI.Show(interactionText);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        interactionUI.Hide();
        DialogueUI.Instance.Hide();
    }

    void HandleDialogueFinished()
    {
        if (!playerInRange)
            return;

        if (!useEvent)
            return;

        EventUI.Instance.Show(eventTitle, eventText);
    }
}