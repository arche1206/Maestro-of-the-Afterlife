using UnityEngine;

// 악보 조각 위에 떠서 조각을 가리키는 화살표.
// 조각이 화면 밖에 있으면 화면 가장자리에 붙어서 조각이 있는 쪽을 가리킨다.
public class ScoreFragmentArrow : MonoBehaviour
{
    [Header("Position")]
    [SerializeField] private float height = 1.45f;
    [SerializeField] private float edgeMargin = 2.2f;

    [Header("Bounce")]
    [SerializeField] private float bounceHeight = 0.12f;
    [SerializeField] private float bounceSpeed = 6f;

    private Transform fragment;
    private Camera cam;

    void Start()
    {
        fragment = transform.parent;
        cam = Camera.main;
    }

    void LateUpdate()
    {
        Vector3 center = cam.transform.position;
        float halfHeight = cam.orthographicSize - edgeMargin;
        float halfWidth = cam.orthographicSize * cam.aspect - edgeMargin;

        Vector3 position = fragment.position + Vector3.up * height;

        // 조각 위쪽이 화면 밖이면 조각 아래에 둔다.
        if (position.y > center.y + halfHeight)
            position.y = fragment.position.y - height;

        position.x = Mathf.Clamp(position.x, center.x - halfWidth, center.x + halfWidth);
        position.y = Mathf.Clamp(position.y, center.y - halfHeight, center.y + halfHeight);

        // 화살표 그림은 아래를 가리키므로, 조각이 있는 방향으로 돌린다.
        Vector3 direction = (fragment.position - position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;

        transform.position = position + direction * Mathf.Sin(Time.time * bounceSpeed) * bounceHeight;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
