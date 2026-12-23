using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float attackCooldown = 0.2f;

    [Header("Shotgun")]
    public float shotgunCooldown = 0.8f;
    public float shotgunAngle = 15f;

    private float nextAttackTime;
    private float nextShotgunTime;

    void Update()
    {
        if (DialogueUI.Instance != null && DialogueUI.Instance.IsDialogueOpen)
            return;

        // 일반 공격과 샷건은 쿨타임이 따로 돈다.
        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
        {
            Shoot(0f);
            nextAttackTime = Time.time + attackCooldown;
        }

        if (Input.GetMouseButtonDown(1) && Time.time >= nextShotgunTime)
        {
            Shoot(0f);
            Shoot(shotgunAngle);
            Shoot(-shotgunAngle);
            nextShotgunTime = Time.time + shotgunCooldown;
        }
    }

    // 조준한 방향에서 angle도만큼 돌려서 한 발 쏜다.
    void Shoot(float angle)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        Vector2 dir = (mousePos - firePoint.position).normalized;
        dir = Quaternion.Euler(0f, 0f, angle) * dir;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity);

        bullet.GetComponent<Bullet>().SetDirection(dir);
    }
}