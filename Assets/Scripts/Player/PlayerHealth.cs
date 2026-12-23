using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int hp = 10;
    public int maxHp = 10;

    public TextMeshProUGUI hpText;
    public Slider hpBar;

    [Header("Hit Effect")]
    public float invincibleTime = 0.5f;
    public float blinkInterval = 0.08f;

    private bool invincible = false;

    private int baseMaxHp;

    private SpriteRenderer spriteRenderer;
    private HitVignette hitVignette;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        hitVignette = HitVignette.Create();

        if (GameManager.Instance != null)
        {
            baseMaxHp = GameManager.Instance.playerMaxHP;
            maxHp = PlayerAbilities.Current.GetMaxHp(baseMaxHp);
            hp = GameManager.Instance.GetPlayerHP();
        }
        else
        {
            baseMaxHp = maxHp;
            maxHp = PlayerAbilities.Current.GetMaxHp(baseMaxHp);
            hp = maxHp;
        }

        UpdateHP();
    }

    // 레벨업에서 능력을 고른 뒤에 부른다. 최대 체력이 늘었으면 현재 체력도 그만큼 같이 늘린다.
    public void RefreshMaxHp()
    {
        int newMaxHp = PlayerAbilities.Current.GetMaxHp(baseMaxHp);

        hp += newMaxHp - maxHp;
        maxHp = newMaxHp;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerHP(hp);
        }

        UpdateHP();
    }

    public void TakeDamage(int damage)
    {
        if (invincible)
            return;

        hp -= damage;

        if (hp < 0)
            hp = 0;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerHP(hp);
        }

        UpdateHP();

        if (hp <= 0)
        {
            if (GameOverUI.Instance != null)
            {
                GameOverUI.Instance.Show();
            }

            Destroy(gameObject);
            return;
        }

        hitVignette.Flash();

        StartCoroutine(InvincibleCoroutine());
    }

    void UpdateHP()
    {
        if (hpText != null)
        {
            hpText.text = "HP : " + hp;
        }

        if (hpBar != null)
        {
            hpBar.maxValue = maxHp;
            hpBar.value = hp;
        }
    }

    IEnumerator InvincibleCoroutine()
    {
        invincible = true;

        float endTime = Time.time + invincibleTime;

        while (Time.time < endTime)
        {
            // blinkInterval마다 반투명한 모습과 원래 모습을 번갈아 보여 준다.
            bool faded = Mathf.FloorToInt((endTime - Time.time) / blinkInterval) % 2 == 0;

            SetAlpha(faded ? 0.4f : 1f);

            yield return null;
        }

        SetAlpha(1f);

        invincible = false;
    }

    void SetAlpha(float alpha)
    {
        Color color = spriteRenderer.color;
        color.a = alpha;

        spriteRenderer.color = color;
    }
}