using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float damage = 1f;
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

        // 게임이 멈춘 동안에는 쏘지 않는다. 레벨업 창에서 카드를 누를 때 음표가 나가는 것을 막는다.
        if (Time.timeScale == 0f)
            return;

        PlayerAbilities abilities = PlayerAbilities.Current;

        // 일반 공격과 샷건은 쿨타임이 따로 돈다.
        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
        {
            Shoot(0f, abilities.attackPierce);
            nextAttackTime = Time.time + attackCooldown * abilities.cooldownRate;
        }

        if (Input.GetMouseButtonDown(1) && Time.time >= nextShotgunTime)
        {
            Shoot(0f, abilities.shotgunPierce);
            Shoot(shotgunAngle, abilities.shotgunPierce);
            Shoot(-shotgunAngle, abilities.shotgunPierce);
            nextShotgunTime = Time.time + shotgunCooldown * abilities.cooldownRate;
        }
    }

    // 조준한 방향에서 angle도만큼 돌려서 한 발 쏜다.
    void Shoot(float angle, bool pierce)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        Vector2 dir = (mousePos - firePoint.position).normalized;
        dir = Quaternion.Euler(0f, 0f, angle) * dir;

        GameObject bulletObject = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity);

        Bullet bullet = bulletObject.GetComponent<Bullet>();

        bullet.damage = PlayerAbilities.Current.GetDamage(damage);
        bullet.pierce = pierce;
        bullet.SetDirection(dir);
    }
}