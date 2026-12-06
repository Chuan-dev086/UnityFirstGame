using TMPro;
using UnityEngine;

// This script keeps track of the player's coins and updates the coin UI.
public class PlayerStats : MonoBehaviour
{
    // How many coins the player currently has.
    public int currentCoins = 0;

    // The TextMeshPro text that displays the coin count.
    public TextMeshProUGUI coinText;

    void Start()
    {
        // Show the starting coin amount on the UI.
        UpdateCoinUI();
    }

    // Add coins to the player's total.
    public void AddCoins(int amount)
    {
        // Increase the coin count.
        currentCoins += amount;

        // Update the UI so it shows the new total.
        UpdateCoinUI();
    }

    // Updates the coin text on the screen.
    void UpdateCoinUI()
    {
        // Only update if a text object was assigned.
        if (coinText != null)
        {
            coinText.text = "Coins: " + currentCoins.ToString();
        }
    }
}
