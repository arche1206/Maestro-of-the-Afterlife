using UnityEngine;
using TMPro;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int hp = 10;

    public TextMeshProUGUI hpText;

    private bool invincible = false;

    void Start()
    {
        UpdateHPText();
    }

    public void TakeDamage(int damage)
    {
        if (invincible) return;

        hp -= damage;

        UpdateHPText();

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

    void UpdateHPText()
    {
        if (hpText != null)
        {
            hpText.text = "HP : " + hp;
        }
    }

    IEnumerator InvincibleCoroutine()
    {
        invincible = true;
        yield return new WaitForSeconds(0.5f);
        invincible = false;
    }
}