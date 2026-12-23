using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    // 쏠 때 PlayerAttack이 정해 준다.
    [HideInInspector] public float damage = 1f;
    [HideInInspector] public bool pierce = false;

    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            // 관통이 있으면 사라지지 않고 뒤에 있는 적까지 맞힌다.
            if (!pierce)
                Destroy(gameObject);

            return;
        }

        ScoreFragmentHealth scoreFragment = other.GetComponent<ScoreFragmentHealth>();

        if (scoreFragment != null)
        {
            scoreFragment.TakeDamage(damage);

            if (!pierce)
                Destroy(gameObject);
        }
    }
}