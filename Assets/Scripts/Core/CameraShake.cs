using System.Collections; // Required for using IEnumerator and coroutines.
using UnityEngine;

// This script shakes the GameObject it is attached to.
// It is usually attached to the Main Camera.
public class CameraShake : MonoBehaviour
{
    // This is a shared reference to the CameraShake script.
    // Other scripts can use CameraShake.Instance to call Shake().
    public static CameraShake Instance;

    // Awake() runs once when the script is loaded, before Start().
    void Awake()
    {
        // Save this CameraShake object as the shared instance.
        Instance = this;
    }

    // This method starts the shake effect.
    // duration controls how long the shake lasts.
    // magnitude controls how strong the shake is.
    public void Shake(float duration, float magnitude)
    {
        // Start the coroutine that performs the actual shaking.
        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    // A coroutine can pause and continue over multiple frames.
    // This one shakes the camera repeatedly until the duration is finished.
    private IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        // This keeps track of how much time has passed since the shake started.
        float elapsed = 0.0f;

        Vector3 originalLocalPos = transform.localPosition;

        // Keep shaking while the elapsed time is less than the duration.
        while (elapsed < duration)
        {
            // Pick a random X offset between -1 and 1,
            // then multiply it by magnitude to control the shake strength.
            float x = Random.Range(-1f, 1f) * magnitude;

            // Pick a random Y offset between -1 and 1,
            // then multiply it by magnitude to control the shake strength.
            float y = Random.Range(-1f, 1f) * magnitude;

            // Move the camera to a random position around its original location.
            // The Z position stays the same so the camera does not move closer or farther away.
            transform.localPosition = new Vector3(
                originalLocalPos.x + x,
                originalLocalPos.y + y,
                originalLocalPos.z
            );

            // Add the time passed since the last frame.
            elapsed += Time.deltaTime;

            // Wait until the next frame before continuing the loop.
            yield return null;
        }

        // After the shake finishes, put the camera back in its original position.
        transform.localPosition = originalLocalPos;
    }
}
