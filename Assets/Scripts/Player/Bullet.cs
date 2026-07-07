using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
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
    other.GetComponent<EnemyHealth>().TakeDamage(1);
    Destroy(gameObject);
}
else if (other.CompareTag("Boss"))
{
    other.GetComponent<BossHealth>().TakeDamage(1);
    Destroy(gameObject);
}
}
}
