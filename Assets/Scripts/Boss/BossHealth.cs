using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public int maxHp = 30;
    private int hp;

    private Slider hpBar;
    private GameObject bossUI;

    void Start()
    {
        hp = maxHp;

        bossUI = GameObject.Find("BossUI");

        if (bossUI != null)
        {
            bossUI.SetActive(true);

            hpBar = bossUI.GetComponentInChildren<Slider>();

            hpBar.maxValue = maxHp;
            hpBar.value = hp;
        }
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;

        if (hpBar != null)
        {
            hpBar.value = hp;
        }

        if (hp <= 0)
        {
            if (bossUI != null)
            {
                bossUI.SetActive(false);
            }

            GameManager.Instance.GameClear();

            Destroy(gameObject);
        }
    }
}