using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public Slider bossHPBar;

    public float maxHP = 100f;
    public float currentHP = 50f;
    public float regenPerSecond = 2f;

    private bool finished = false;

    void Start()
    {
        currentHP = 120f;

        if (bossHPBar != null)
        {
            bossHPBar.minValue = 0f;
            bossHPBar.maxValue = maxHP;
            bossHPBar.value = currentHP;
        }
    }

    void Update()
    {
        if (finished)
            return;

        currentHP += regenPerSecond * Time.deltaTime;

        if (currentHP >= maxHP)
        {
            currentHP = maxHP;
            UpdateHPBar();
            GameOver();
            return;
        }

        UpdateHPBar();
    }

    public void DamageFromScore(float damage)
    {
        if (finished)
            return;

        currentHP -= damage;

        if (currentHP <= 0f)
        {
            currentHP = 0f;
            UpdateHPBar();
            BossDefeated();
            return;
        }

        UpdateHPBar();
    }

    void UpdateHPBar()
    {
        if (bossHPBar != null)
            bossHPBar.value = currentHP;
    }

    void BossDefeated()
    {
        finished = true;

        Debug.Log("최종 보스 처치!");

        if (StageTimer.Instance != null)
            StageTimer.Instance.FinishRun();

        Destroy(gameObject);
    }

    void GameOver()
    {
        finished = true;

        Debug.Log("악보 완성! 플레이어 게임오버!");

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
    }
}