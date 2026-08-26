using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public BoxCollider2D mapBounds;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = new Vector3(
            target.position.x,
            target.position.y,
            transform.position.z
        );

        Vector3 smoothPosition = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        if (mapBounds != null)
        {
            float cameraHalfHeight = GetComponent<Camera>().orthographicSize;
            float cameraHalfWidth = cameraHalfHeight * GetComponent<Camera>().aspect;

            float minX = mapBounds.bounds.min.x + cameraHalfWidth;
            float maxX = mapBounds.bounds.max.x - cameraHalfWidth;
            float minY = mapBounds.bounds.min.y + cameraHalfHeight;
            float maxY = mapBounds.bounds.max.y - cameraHalfHeight;

            smoothPosition.x = Mathf.Clamp(smoothPosition.x, minX, maxX);
            smoothPosition.y = Mathf.Clamp(smoothPosition.y, minY, maxY);
        }

        transform.position = smoothPosition;
    }
}