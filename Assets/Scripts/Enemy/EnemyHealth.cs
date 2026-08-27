using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int hp = 3;

    private bool isDead = false;

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        hp -= damage;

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