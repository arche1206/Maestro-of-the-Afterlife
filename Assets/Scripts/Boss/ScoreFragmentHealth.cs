using UnityEngine;

public class ScoreFragmentHealth : MonoBehaviour
{
    public float maxHP = 10f;
    public float hp = 10f;

    [SerializeField] private float healthBarHeight = 0.8f;

    private bool destroyed = false;
    private HealthBar healthBar;

    void Start()
    {
        hp = maxHP;

        healthBar = HealthBar.Create(transform, healthBarHeight);
    }

    public void TakeDamage(float damage)
    {
        if (destroyed)
            return;

        hp -= damage;

        if (healthBar != null)
            healthBar.SetRatio(hp / maxHP);

        // 공격력에 소수가 섞이면 계산 오차로 0 대신 0.0000001 같은 값이 남을 수 있다.
        if (hp <= 0.001f)
        {
            hp = 0f;
            DestroyFragment();
        }
    }

    void DestroyFragment()
    {
        if (destroyed)
            return;

        destroyed = true;

        BossHealth boss = FindFirstObjectByType<BossHealth>();

        if (boss != null)
        {
            boss.DamageFromScore(10f);
        }

        Destroy(gameObject);
    }
}