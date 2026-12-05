using UnityEngine;

// This script makes the camera follow a target and keeps the view inside map boundaries.
public class CameraFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    // The object the camera should follow, usually the player.
    public Transform target;

    // Keeps the camera 10 units behind the scene in 2D.
    private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Boundary Limit Settings")]
    // Turn this on to stop the camera from showing outside the map.
    public bool useBounds = true;

    // Bottom-left limit of the map.
    public Vector2 minBounds;

    // Top-right limit of the map.
    public Vector2 maxBounds;

    // Reference to the camera component.
    private Camera cam;

    void Start()
    {
        // Find the Camera component in this object or its children.
        cam = GetComponentInChildren<Camera>();
    }

    // LateUpdate runs after normal Update, which is good for camera following.
    void LateUpdate()
    {
        // Stop if no target is assigned.
        if (target == null)
            return;

        // Get the position the camera wants to move to.
        Vector3 targetPos = target.position + offset;

        // Apply boundary limits if enabled and a camera exists.
        if (useBounds && cam != null)
        {
            // Half the visible height of an orthographic camera.
            float camHalfHeight = cam.orthographicSize;

            // Half the visible width, based on the screen aspect ratio.
            float camHalfWidth = camHalfHeight * cam.aspect;

            // Keep the camera's X position inside the map.
            float clampedX = Mathf.Clamp(
                targetPos.x,
                minBounds.x + camHalfWidth,
                maxBounds.x - camHalfWidth
            );

            // Keep the camera's Y position inside the map.
            float clampedY = Mathf.Clamp(
                targetPos.y,
                minBounds.y + camHalfHeight,
                maxBounds.y - camHalfHeight
            );

            // Use the clamped X and Y values while keeping the original Z offset.
            targetPos = new Vector3(clampedX, clampedY, offset.z);
        }

        // Move the camera to the final position.
        transform.position = targetPos;
    }
}
