using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    public Transform firePoint;

    private SpriteRenderer spriteRenderer;
    private float firePointX;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        firePointX = Mathf.Abs(firePoint.localPosition.x);
    }

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mousePos.x < transform.position.x)
        {
            spriteRenderer.flipX = true;

            firePoint.localPosition = new Vector3(
                -firePointX,
                firePoint.localPosition.y,
                firePoint.localPosition.z
            );
        }
        else
        {
            spriteRenderer.flipX = false;

            firePoint.localPosition = new Vector3(
                firePointX,
                firePoint.localPosition.y,
                firePoint.localPosition.z
            );
        }
    }
}