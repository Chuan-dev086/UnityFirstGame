using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform target;

    private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Boundary Limit Settings")]
    public bool useBounds = true;

    public Vector2 minBounds;

    public Vector2 maxBounds;

    private Camera cam;

    void Start()
    {
        cam = GetComponentInChildren<Camera>();
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 targetPos = target.position + offset;

        if (useBounds && cam != null)
        {
            float camHalfHeight = cam.orthographicSize;
            float camHalfWidth = camHalfHeight * cam.aspect;

            float clampedX = Mathf.Clamp(
                targetPos.x,
                minBounds.x + camHalfWidth,
                maxBounds.x - camHalfWidth
            );

            float clampedY = Mathf.Clamp(
                targetPos.y,
                minBounds.y + camHalfHeight,
                maxBounds.y - camHalfHeight
            );

            targetPos = new Vector3(clampedX, clampedY, offset.z);
        }

        transform.position = targetPos;
    }
}
