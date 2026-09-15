using UnityEngine;

public class BossAttackTile : MonoBehaviour
{
    public int damage = 2;
    public float warningTime = 1f;
    public float attackDuration = 0.5f;

    void Start()
    {
        Invoke(nameof(ActivateAttack), warningTime);
        Destroy(gameObject, warningTime + attackDuration);
    }

    void ActivateAttack()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            transform.position,
            new Vector2(3f, 3f),
            0f
        );

        foreach (Collider2D hit in hits)
        {
            PlayerHealth player = hit.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(damage);
                return;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(3f, 3f, 0f)
        );
    }
}