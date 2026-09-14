using UnityEngine;

public class DrumAttackEffect : MonoBehaviour
{
    public int damage = 1;

    private bool hitPlayer;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hitPlayer)
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (playerHealth == null)
            playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(damage);
        hitPlayer = true;
    }
}