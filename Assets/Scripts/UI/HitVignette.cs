using UnityEngine;
using UnityEngine.UI;

// 플레이어가 맞았을 때 화면 가장자리를 잠시 보라색으로 물들인다.
// 색, 진하기, 시간은 Assets/Resources의 HitVignette 프리팹에서 바꾼다.
public class HitVignette : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float fadeTime = 0.6f;

    private float maxAlpha;
    private float timer;

    public static HitVignette Create()
    {
        return Instantiate(Resources.Load<HitVignette>("HitVignette"));
    }

    void Awake()
    {
        // 프리팹 이미지의 투명도를 가장 진할 때의 값으로 쓴다.
        maxAlpha = image.color.a;

        SetAlpha(0f);
    }

    public void Flash()
    {
        timer = fadeTime;

        SetAlpha(maxAlpha);
    }

    void Update()
    {
        if (timer <= 0f)
            return;

        // 게임 오버로 시간이 멈춰도 끝까지 사라지도록 unscaledDeltaTime을 쓴다.
        timer -= Time.unscaledDeltaTime;

        SetAlpha(maxAlpha * Mathf.Clamp01(timer / fadeTime));
    }

    void SetAlpha(float alpha)
    {
        Color color = image.color;
        color.a = alpha;

        image.color = color;
        image.enabled = alpha > 0f;
    }
}
