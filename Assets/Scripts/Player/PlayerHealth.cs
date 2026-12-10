using TMPro; // Required for using TextMeshPro component
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Required for using the Slider component.

// This script keeps track of the player's health.
// Other scripts can call TakeDamage() to hurt the player.
public class PlayerHealth : MonoBehaviour
{
    [Header("HP Settings")]
    // The maximum health the player can have.
    public float maxHealth = 100f;

    // The player's current health.
    // This is private so other scripts cannot change it directly.
    private float currentHealth;

    [Header("UI References")]
    // This stores the UI Slider that displays the player's health.
    // You can assign it in the Unity Inspector.
    public Slider healthBar;

    // This stores the TextMeshPro text that displays the player's health as numbers.
    // Example: "100/100"
    public TextMeshProUGUI healthText;

    // Game Over panel (hidden at start) shown when the player dies.
    public GameObject gameOverPanel;

    // Start() runs once before the first frame update.
    void Start()
    {
        // Carry health over from the previous floor, or start full on a new run.
        currentHealth = RunState.Health > 0f ? RunState.Health : maxHealth;

        // Only update the health bar if one has been assigned in the Inspector.
        if (healthBar != null)
        {
            // Set the slider's maximum value to match the player's maximum health.
            healthBar.maxValue = maxHealth;

            // Set the slider's starting value to the player's current health.
            healthBar.value = currentHealth;
        }

        // Update both the health bar and the health text at the start.
        UpdateHealthUI();
    }

    // This method is public, so other scripts can call it.
    // "damageAmount" is how much health the player should lose.
    public void TakeDamage(float damageAmount)
    {
        // Subtract the damage from the player's current health and clamp to 0.
        currentHealth = Mathf.Max(0f, currentHealth - damageAmount);
        RunState.Health = currentHealth;

        // Check whether a CameraShake object exists.
        // CameraShake.Instance is a shared reference to the CameraShake script.
        // The null check prevents an error if no CameraShake exists in the scene.
        if (CameraShake.Instance != null)
        {
            // Play the camera shake effect.
            // The two values are passed to your CameraShake script.
            // Their exact meaning depends on how Shake() is written,
            // but they usually represent duration and strength.
            CameraShake.Instance.Shake(0.2f, 0.3f);
        }

        // Print the remaining health to the Unity Console.
        // This is useful for testing and debugging.
        Debug.Log("Player hit ! HP:" + currentHealth);

        // Update both the health bar and the health text
        // so they show the new health value.
        UpdateHealthUI();

        // If health reaches zero or below, the player dies.
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // This method updates all health-related UI elements.
    // It updates the slider and the number text together.
    void UpdateHealthUI()
    {
        // If a health bar exists, set its value to the current health.
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        // If health text exists, display the current health and maximum health.
        if (healthText != null)
        {
            // Mathf.CeilToInt rounds the health up to a whole number.
            // Example: 89.2 becomes 90.
            // ToString() converts the number into text so it can be displayed.
            healthText.text =
                Mathf.CeilToInt(currentHealth).ToString() + "/" + maxHealth.ToString();
        }
    }

    // This method handles what happens when the player dies.
    void Die()
    {
        // Print a message to the Console to show the game is over.
        Debug.Log("Player Die! Game Over!");

        // Hide and disable the player GameObject.
        // This also stops its scripts and collisions from running.
        gameObject.SetActive(false);

        RunState.IsGameOver = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    // Hook this to the Restart button's OnClick. Resets the run and reloads the scene.
    public void Restart()
    {
        RunState.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
