using UnityEngine;

public class ScoreFragmentHealth : MonoBehaviour
{
    public int maxHP = 10;
    public int hp = 10;

    [SerializeField] private float healthBarHeight = 0.8f;

    private bool destroyed = false;
    private HealthBar healthBar;

    void Start()
    {
        hp = maxHP;

        healthBar = HealthBar.Create(transform, healthBarHeight);
    }

    public void TakeDamage(int damage)
    {
        if (destroyed)
            return;

        hp -= damage;

        if (healthBar != null)
            healthBar.SetRatio((float)hp / maxHP);

        if (hp <= 0)
        {
            hp = 0;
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