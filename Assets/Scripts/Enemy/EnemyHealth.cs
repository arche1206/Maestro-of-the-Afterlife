using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 3;

    private bool isDead = false;

    private int maxHp;
    private HealthBar healthBar;

    void Awake()
    {
        maxHp = hp;
    }

    void Start()
    {
        // 보스는 화면 위쪽에 전용 체력 바가 있다.
        if (GetComponent<BossHealth>() != null)
            return;

        float top = GetComponent<Collider2D>().bounds.max.y - transform.position.y;

        healthBar = HealthBar.Create(transform, top + 0.35f);
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        hp -= damage;

        if (healthBar != null)
            healthBar.SetRatio((float)hp / maxHp);

        if (hp <= 0)
        {
            isDead = true;

            StageManager stageManager = FindFirstObjectByType<StageManager>();

            if (stageManager != null)
            {
                stageManager.EnemyDied();
            }

            Destroy(gameObject);
        }
    }
}