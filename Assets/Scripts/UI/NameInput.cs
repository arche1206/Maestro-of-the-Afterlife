using System;
using System.Runtime.InteropServices;
using System.Text;
using TMPro;
using UnityEngine;

// 랭킹에 올릴 이름을 적는 칸. Enter를 누르거나 칸을 클릭하면 적기 시작한다.
//
// WebGL에서는 유니티가 한글 입력을 받지 못한다. 그래서 브라우저에 보이지 않는 입력 칸을 하나 만들어
// 거기에 적게 하고, 적힌 글자를 매 프레임 가져와서 보여 준다. (Assets/Plugins/WebGL/NameInput.jslib)
public class NameInput : MonoBehaviour
{
    // 이 값을 늘리면 Firebase 규칙에 적은 이름 길이도 같이 늘려야 한다.
    [SerializeField] private int maxLength = 8;

    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text hintText;

    // 이름을 적고 Enter를 누르면 그 이름을 넘겨준다.
    public event Action<string> Submitted;

    // 이름을 적고 있는 동안 true다.
    public bool IsTyping { get; private set; }

    private string typed = "";

    public void SetText(string text)
    {
        typed = Clean(text);
    }

    void Update()
    {
        ShowText();

        if (Input.GetMouseButtonDown(0))
        {
            if (RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, Input.mousePosition))
                StartTyping();
            else if (IsTyping)
                StopTyping();
        }
        else if (IsTyping)
        {
            ReadKeyboard();
        }
        else if (Input.GetKeyDown(KeyCode.Return))
        {
            StartTyping();
        }
    }

    // 기록을 올리는 동안에는 RankingUI가 이 스크립트를 꺼 둔다.
    void OnDisable()
    {
        if (IsTyping)
            StopTyping();

        nameText.text = typed;
        hintText.text = "";
    }

    void ShowText()
    {
        if (IsTyping)
        {
            // 글자 끝에서 막대가 깜빡인다. 게임이 멈춰 있어서 unscaledTime을 쓴다.
            string caret = Time.unscaledTime % 1f < 0.5f ? "|" : "";

            nameText.text = Clean(typed + GetComposingText()) + caret;
            hintText.text = "[Enter] 등록하기   [Esc] 취소";
        }
        else
        {
            nameText.text = typed != "" ? typed : "<color=#9C8668>이름을 적어 주세요</color>";
            hintText.text = "[Enter] 이름 적기";
        }
    }

    void Submit()
    {
        // 빈칸이면 등록하지 않고 계속 적게 둔다.
        if (typed.Trim() == "")
            return;

        StopTyping();
        Submitted?.Invoke(typed.Trim());
    }

    string Clean(string text)
    {
        string clean = RemoveBadCharacters(text, nameText.font);

        return clean.Length > maxLength ? clean.Substring(0, maxLength) : clean;
    }

    // 글자, 숫자, 키보드에 있는 기호만 남긴다.
    // < >는 글자 크기를 바꾸는 태그로 쓰일 수 있고, 글꼴에 없는 글자는 네모로 나와서 뺀다.
    public static string RemoveBadCharacters(string text, TMP_FontAsset font)
    {
        StringBuilder clean = new StringBuilder();

        foreach (char c in text)
        {
            bool isSymbol = c >= ' ' && c <= '~' && c != '<' && c != '>';

            if ((isSymbol || char.IsLetterOrDigit(c)) && font.HasCharacter(c))
                clean.Append(c);
        }

        return clean.ToString();
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void NameInputOpen(string text, int maxLength);
    [DllImport("__Internal")] private static extern string NameInputGetText();
    [DllImport("__Internal")] private static extern int NameInputTakeEnter();
    [DllImport("__Internal")] private static extern int NameInputIsFocused();
    [DllImport("__Internal")] private static extern void NameInputClose();

    void StartTyping()
    {
        IsTyping = true;

        // 이 설정이 켜져 있으면 유니티가 모든 키를 가져가서, 브라우저 입력 칸에 글자가 들어가지 않는다.
        WebGLInput.captureAllKeyboardInput = false;

        NameInputOpen(typed, maxLength);
    }

    void StopTyping()
    {
        typed = Clean(NameInputGetText());
        IsTyping = false;

        NameInputClose();

        WebGLInput.captureAllKeyboardInput = true;

        // 적는 동안 뗀 키를 유니티는 아직 눌린 줄 안다. 지우지 않으면 로비에서 혼자 걸어간다.
        Input.ResetInputAxes();
    }

    void ReadKeyboard()
    {
        typed = Clean(NameInputGetText());

        if (NameInputTakeEnter() == 1)
            Submit();
        else if (NameInputIsFocused() == 0)
            StopTyping();
    }

    // 브라우저 입력 칸의 글자에는 조합 중인 한글도 이미 들어 있다.
    string GetComposingText()
    {
        return "";
    }
#else
    void StartTyping()
    {
        IsTyping = true;
        Input.imeCompositionMode = IMECompositionMode.On;
    }

    void StopTyping()
    {
        typed = Clean(typed + GetComposingText());

        IsTyping = false;
        Input.imeCompositionMode = IMECompositionMode.Auto;
    }

    void ReadKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            StopTyping();
            return;
        }

        foreach (char c in Input.inputString)
        {
            if (c == '\n' || c == '\r')
            {
                Submit();
                return;
            }

            if (c != '\b')
                typed = Clean(typed + c);
            else if (typed.Length > 0)
                typed = typed.Substring(0, typed.Length - 1);
        }
    }

    // 아직 완성되지 않은 한글 글자.
    string GetComposingText()
    {
        return Input.compositionString;
    }
#endif
}
