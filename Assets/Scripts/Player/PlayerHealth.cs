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

    private bool invincible = false;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            maxHp = GameManager.Instance.playerMaxHP;
            hp = GameManager.Instance.GetPlayerHP();
        }
        else
        {
            hp = maxHp;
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
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }

            Destroy(gameObject);
            return;
        }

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
        yield return new WaitForSeconds(0.5f);
        invincible = false;
    }
}