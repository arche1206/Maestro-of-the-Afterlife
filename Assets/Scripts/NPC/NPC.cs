using UnityEngine;

public class NPC : MonoBehaviour
{
    [SerializeField] private string interactionText = "[F] 대화하기";

    [TextArea]
    [SerializeField] private string[] dialogue;

    private bool playerInRange;

    private InteractionUI interactionUI;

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
            DialogueUI.Instance.StartDialogue(dialogue);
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
}