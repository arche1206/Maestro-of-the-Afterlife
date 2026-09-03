using UnityEngine;

public class TrumpetAttack : MonoBehaviour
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
        {
            player = playerObject.transform;
            Debug.Log("Trumpet: Player 찾음");
        }
        else
        {
            Debug.LogError("Trumpet: Player 태그를 가진 오브젝트를 찾지 못함");
        }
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
        if (bulletPrefab == null)
        {
            Debug.LogError("Trumpet: Bullet Prefab이 비어 있음");
            return;
        }

        if (firePoint == null)
        {
            Debug.LogError("Trumpet: Fire Point가 비어 있음");
            return;
        }

        Vector2 dir = (player.position - firePoint.position).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        TrumpetBullet trumpetBullet = bullet.GetComponent<TrumpetBullet>();

        if (trumpetBullet != null)
        {
            trumpetBullet.SetDirection(dir);
            Debug.Log("Trumpet: 음파 발사!");
        }
        else
        {
            Debug.LogError("Trumpet: Bullet Prefab에 TrumpetBullet.cs가 없음");
        }
    }
}