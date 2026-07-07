using UnityEngine;

public class BossAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float attackInterval = 2f;

    private Transform player;
    private float timer;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            timer = 0;

            int pattern = Random.Range(0, 2);

            if (pattern == 0)
                ThreeShot();
            else
                CircleShot();
        }
    }

    void ThreeShot()
    {
        Vector2 dir = (player.position - firePoint.position).normalized;

        Shoot(dir, 0);
        Shoot(dir, 15);
        Shoot(dir, -15);
    }

    void CircleShot()
    {
        for (int i = 0; i < 16; i++)
        {
            float angle = i * 22.5f;

            Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.right;

            Shoot(dir, 0);
        }
    }

    void Shoot(Vector2 dir, float angle)
    {
        Quaternion rot = Quaternion.Euler(0, 0, angle);

        Vector2 newDir = rot * dir;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity);

        bullet.GetComponent<EnemyBullet>().SetDirection(newDir);
    }
}