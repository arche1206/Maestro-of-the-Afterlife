using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 3f;
    private Transform player;

    void Start()
{
    GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

    if (playerObj != null)
        player = playerObj.transform;
}

    void Update()
{
    if (player == null) return;

    Vector2 dir = (player.position - transform.position).normalized;

    transform.position += (Vector3)(dir * speed * Time.deltaTime);
}
}