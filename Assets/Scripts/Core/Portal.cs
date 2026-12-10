using UnityEngine;
using UnityEngine.SceneManagement;

// Handles the portal that sends the player to the next level.
public class Portal : MonoBehaviour
{
    // Called when another collider enters the portal's trigger area.
    void OnTriggerEnter2D(Collider2D other)
    {
        // Debug message showing what touched the portal.
        Debug.Log("Got something touching the portal! Name: " + other.name);

        // Only react if the object is the player.
        if (other.CompareTag("Player"))
        {
            Debug.Log("Next Level!");

            // Count the new floor; coins and health carry over through RunState.
            RunState.Floor++;

            // Reload the current scene to start the next level.
            // In this project, reloading the scene acts as the level loop.
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
