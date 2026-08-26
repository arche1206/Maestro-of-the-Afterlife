using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField] private string nextScene;
    [SerializeField] private string interactionText = "[F] 제1무대로 이동";

    private bool playerInRange;
    private InteractionUI interactionUI;
    private PlayerHealth playerHealth;

    private void Start()
    {
        interactionUI = FindObjectOfType<InteractionUI>();
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.F))
        {
            if (playerHealth != null && GameManager.Instance != null)
            {
                GameManager.Instance.SetPlayerHP(playerHealth.hp);
            }

            SceneManager.LoadScene(nextScene);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("Enter");

        playerInRange = true;
        playerHealth = other.GetComponent<PlayerHealth>();

        if (interactionUI != null)
        {
            interactionUI.Show(interactionText);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
        playerHealth = null;

        if (interactionUI != null)
        {
            interactionUI.Hide();
        }
    }
}