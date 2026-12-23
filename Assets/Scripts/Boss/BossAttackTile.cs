using UnityEngine;

// 보스가 바닥에 까는 공격 한 칸. 타일 공격과 현 튕기기가 같이 쓴다.
// 안쪽 칸(Fill)이 점점 커지다가 바깥 칸을 꽉 채우는 순간, 번쩍하면서 한 번 때린다.
public class BossAttackTile : MonoBehaviour
{
    public int damage = 2;
    public float attackDuration = 0.5f;

    // 보이는 칸 크기 중에서 실제로 맞는 범위의 비율
    public float hitRatio = 0.98f;

    // 깔리고 나서 때리기까지 걸리는 시간. BossManager가 패턴마다 정해 준다.
    [HideInInspector] public float warningTime = 1f;

    [Header("Fill")]
    [SerializeField] private SpriteRenderer fill;
    [SerializeField] private Vector3 fillStartScale = new Vector3(0f, 0f, 1f);
    [SerializeField] private Color hitColor = Color.white;

    private float timer;
    private bool activated;

    void Awake()
    {
        // 씬에 위치 표시로 놓아둔 칸에서는 안 보여야 해서, 프리팹에서는 꺼져 있다.
        fill.transform.localScale = fillStartScale;
        fill.gameObject.SetActive(true);
    }

    void Start()
    {
        Destroy(gameObject, warningTime + attackDuration);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer < warningTime)
        {
            fill.transform.localScale = Vector3.Lerp(fillStartScale, Vector3.one, timer / warningTime);
            return;
        }

        if (!activated)
        {
            activated = true;

            fill.transform.localScale = Vector3.one;
            GetComponent<SpriteRenderer>().enabled = false;

            ActivateAttack();
        }

        // 때린 뒤에는 번쩍한 색이 서서히 사라진다. 이때 밟는 것은 안전하다.
        Color color = hitColor;
        color.a = hitColor.a * Mathf.Clamp01(1f - (timer - warningTime) / attackDuration);
        fill.color = color;
    }

    void ActivateAttack()
    {
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            transform.position,
            transform.localScale * hitRatio,
            0f
        );

        foreach (Collider2D hit in hits)
        {
            PlayerHealth player = hit.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.TakeDamage(damage);
                return;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(
            transform.position,
            transform.localScale * hitRatio
        );
    }
}
