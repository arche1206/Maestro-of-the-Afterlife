using UnityEngine;

public class ScoreFragment : MonoBehaviour
{
    public float bossDamage = 10f;

    private bool destroyed = false;

    private void OnDestroy()
    {
        if (destroyed)
            return;

        destroyed = true;

        BossHealth boss = FindFirstObjectByType<BossHealth>();

        if (boss != null)
        {
            boss.DamageFromScore(bossDamage);
        }
    }
}