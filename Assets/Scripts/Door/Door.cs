using UnityEngine;
using UnityEngine.SceneManagement;
using System.Text;

public class Door : MonoBehaviour
{
    [System.Serializable]
    public class DoorChoice
    {
        public KeyCode key = KeyCode.F;
        public string sceneName;
        public string displayName = "이동";
    }

    [SerializeField] private DoorChoice[] choices = new DoorChoice[1];
    [SerializeField] private InteractionUI interactionUI;

    private bool playerInRange;
    private PlayerHealth playerHealth;

    private void Update()
    {
        if (!playerInRange)
            return;

        // 레벨업 능력을 고르기 전에 다음 스테이지로 넘어가는 것을 막는다.
        if (LevelUpUI.Instance != null && LevelUpUI.Instance.IsLevelingUp)
            return;

        if (choices == null)
            return;

        foreach (DoorChoice choice in choices)
        {
            if (choice == null)
                continue;

            if (Input.GetKeyDown(choice.key))
            {
                MoveToScene(choice.sceneName);
                return;
            }
        }
    }

    private void MoveToScene(string sceneName)
{
    if (string.IsNullOrEmpty(sceneName))
        return;

    if (playerHealth != null && GameManager.Instance != null)
    {
        Debug.Log("Door 이동 전 Player HP : " + playerHealth.hp);
        Debug.Log("Door 이동 전 GameManager HP : " + GameManager.Instance.GetPlayerHP());

        GameManager.Instance.SetPlayerHP(playerHealth.hp);

        Debug.Log("Door 저장 후 GameManager HP : " + GameManager.Instance.GetPlayerHP());
    }

    SceneManager.LoadScene(sceneName);
}

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;
        playerHealth = other.GetComponent<PlayerHealth>();

        ShowChoices();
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

    private void ShowChoices()
    {
        if (interactionUI == null || choices == null)
            return;

        StringBuilder text = new StringBuilder();

        foreach (DoorChoice choice in choices)
        {
            if (choice == null)
                continue;

            if (string.IsNullOrEmpty(choice.sceneName))
                continue;

            if (text.Length > 0)
                text.Append("    ");

            text.Append("[");
            text.Append(choice.key);
            text.Append("] ");
            text.Append(choice.displayName);
        }

        if (text.Length > 0)
        {
            interactionUI.Show(text.ToString());
        }
    }
}