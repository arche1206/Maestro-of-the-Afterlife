using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
{
    if (DialogueUI.Instance != null && DialogueUI.Instance.IsDialogueOpen)
    {
        rb.velocity = Vector2.zero;
        return;
    }

    moveInput.x = Input.GetAxisRaw("Horizontal");
    moveInput.y = Input.GetAxisRaw("Vertical");

    moveInput.Normalize();
}

    void FixedUpdate()
    {
        rb.velocity = moveInput * moveSpeed * PlayerAbilities.Current.moveSpeedRate;
    }
}