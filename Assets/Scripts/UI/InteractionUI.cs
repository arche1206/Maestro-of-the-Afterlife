using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance;

    [SerializeField] private GameObject interactionObject;
    [SerializeField] private TextMeshProUGUI interactionText;

    private void Awake()
    {
        Instance = this;
        interactionObject.SetActive(false);
    }

    public void Show(string text)
    {
        interactionText.text = text;
        interactionObject.SetActive(true);
    }

    public void Hide()
    {
        interactionObject.SetActive(false);
    }
}