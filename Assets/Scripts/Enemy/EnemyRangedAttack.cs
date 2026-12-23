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
            Shoot((player.position - firePoint.position).normalized);
        }
    }

    // 보스전에서는 BossManager가 패턴 차례에 방향을 정해서 직접 부른다.
    public void Shoot(Vector2 dir)
    {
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