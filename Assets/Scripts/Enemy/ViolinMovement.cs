using UnityEngine;

public class ViolinMovement : MonoBehaviour
{
    public float speed = 3f;
    public float stopDistance = 5f;

    private Transform player;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > stopDistance)
        {
            Vector2 dir =
                (player.position - transform.position).normalized;

            transform.position +=
                (Vector3)(dir * speed * Time.deltaTime);
        }
    }
}