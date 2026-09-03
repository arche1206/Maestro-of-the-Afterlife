using UnityEngine;

public class EnemyDirection : MonoBehaviour
{
    public enum DirectionType
    {
        FlipOnly,
        Trumpet
    }

    public DirectionType directionType = DirectionType.FlipOnly;
    public bool reverseFlip = false;
    public float maxRotation = 15f;

    private Transform player;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (player == null || spriteRenderer == null)
            return;

        Vector2 direction = player.position - transform.position;

        bool flip = direction.x < 0;

        if (reverseFlip)
        {
            flip = !flip;
        }

        spriteRenderer.flipX = flip;

        if (directionType == DirectionType.FlipOnly)
        {
            transform.rotation = Quaternion.identity;
        }
        else if (directionType == DirectionType.Trumpet)
        {
            float angle = Mathf.Atan2(direction.y, Mathf.Abs(direction.x)) * Mathf.Rad2Deg;

            if (direction.x < 0)
            {
                angle = -angle;
            }

            angle = Mathf.Clamp(angle, -maxRotation, maxRotation);

            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}