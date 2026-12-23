using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI textUI;

    // 패널은 프리팹에서 꺼진 채로 시작한다. Start에서 끄면 안 된다.
    // Start는 패널이 처음 켜질 때 불려서, 방금 띄운 안내문을 바로 꺼 버린다.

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