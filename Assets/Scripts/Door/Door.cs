using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField] private string nextScene;
    [SerializeField] private string interactionText = "[F] 제1무대로 이동";

    private bool playerInRange;
    private InteractionUI interactionUI;

    private void Start()
    {
        interactionUI = FindObjectOfType<InteractionUI>();
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            SceneManager.LoadScene(nextScene);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
{
    if (!other.CompareTag("Player"))
        return;

    Debug.Log("Enter");

    playerInRange = true;
    interactionUI.Show(interactionText);
}

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        interactionUI.Hide();
    }
}