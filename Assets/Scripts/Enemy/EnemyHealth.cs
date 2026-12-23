using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float hp = 3f;

    private bool isDead = false;

    private float maxHp;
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

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        hp -= damage;

        if (healthBar != null)
            healthBar.SetRatio(hp / maxHp);

        // 공격력에 소수가 섞이면 계산 오차로 0 대신 0.0000001 같은 값이 남을 수 있다.
        if (hp <= 0.001f)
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