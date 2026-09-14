using UnityEngine;

public class ViolinAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float attackInterval = 2f;
    public float spreadAngle = 15f;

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
        if (player == null)
            return;

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            timer = 0f;
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        Vector2 direction =
            (player.position - firePoint.position).normalized;

        ShootOne(direction);
        ShootOne(RotateDirection(direction, spreadAngle));
        ShootOne(RotateDirection(direction, -spreadAngle));
    }

    void ShootOne(Vector2 direction)
    {
        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        ViolinBullet violinBullet =
            bullet.GetComponent<ViolinBullet>();

        if (violinBullet != null)
            violinBullet.SetDirection(direction);
    }

    Vector2 RotateDirection(Vector2 direction, float angle)
    {
        float radian = angle * Mathf.Deg2Rad;

        float x =
            direction.x * Mathf.Cos(radian) -
            direction.y * Mathf.Sin(radian);

        float y =
            direction.x * Mathf.Sin(radian) +
            direction.y * Mathf.Cos(radian);

        return new Vector2(x, y).normalized;
    }
}