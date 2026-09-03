using UnityEngine;

public class EnemyRangedAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float attackInterval = 2f;

    private Transform player;
    private float timer;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
            player = playerObject.transform;
    }

    void Update()
    {
        if (player == null) return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            timer = 0;
            Shoot();
        }
    }

    void Shoot()
    {
        Vector2 dir =
            (player.position - firePoint.position).normalized;

        ShootOne(dir, 0);
        ShootOne(dir, 15);
        ShootOne(dir, -15);
    }

    void ShootOne(Vector2 dir, float angle)
    {
        Quaternion rot = Quaternion.Euler(0, 0, angle);
        Vector2 newDir = rot * dir;

        GameObject bullet =
            Instantiate(
                bulletPrefab,
                firePoint.position,
                Quaternion.identity);

        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();

        if (enemyBullet != null)
            enemyBullet.SetDirection(newDir);
    }
}