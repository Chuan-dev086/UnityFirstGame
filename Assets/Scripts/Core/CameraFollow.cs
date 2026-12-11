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

    // The room limits come from here.
    private LevelGenerator levelGenerator;

    // Reference to the camera component.
    private Camera cam;

    void Start()
    {
        // Find the Camera component in this object or its children.
        cam = GetComponentInChildren<Camera>();

        levelGenerator = FindFirstObjectByType<LevelGenerator>();
    }

    // Clamps one axis. If the room is smaller than the view on this axis,
    // the camera stays centered on the room (plain Mathf.Clamp breaks when min > max).
    static float ClampAxis(float value, float min, float max, float halfView)
    {
        if (max - min <= halfView * 2f)
            return (min + max) * 0.5f;
        return Mathf.Clamp(value, min + halfView, max - halfView);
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
        if (useBounds && cam != null && levelGenerator != null)
        {
            // Half the visible height of an orthographic camera.
            float camHalfHeight = cam.orthographicSize;

            // Half the visible width, based on the screen aspect ratio.
            float camHalfWidth = camHalfHeight * cam.aspect;

            // Keep the camera inside the room, walls included.
            float clampedX = ClampAxis(targetPos.x, levelGenerator.OuterMin.x, levelGenerator.OuterMax.x, camHalfWidth);
            float clampedY = ClampAxis(targetPos.y, levelGenerator.OuterMin.y, levelGenerator.OuterMax.y, camHalfHeight);

            // Use the clamped X and Y values while keeping the original Z offset.
            targetPos = new Vector3(clampedX, clampedY, offset.z);
        }

        // Move the camera to the final position.
        transform.position = targetPos;
    }
}
