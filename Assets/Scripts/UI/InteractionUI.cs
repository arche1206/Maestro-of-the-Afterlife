using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI textUI;

    private void Start()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    public void Show(string text)
    {
        if (panel == null || textUI == null)
            return;

        textUI.text = text;
        panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel == null)
            return;

        panel.SetActive(false);
    }
}