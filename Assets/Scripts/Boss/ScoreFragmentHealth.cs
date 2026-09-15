using UnityEngine;

public class ScoreFragmentHealth : MonoBehaviour
{
    public int maxHP = 10;
    public int hp = 10;

    private bool destroyed = false;

    void Start()
    {
        hp = maxHP;
    }

    public void TakeDamage(int damage)
    {
        if (destroyed)
            return;

        hp -= damage;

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