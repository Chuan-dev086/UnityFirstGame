using TMPro;
using UnityEngine;

// This script keeps track of the player's coins and updates the coin UI.
public class PlayerStats : MonoBehaviour
{
    // How many coins the player currently has.
    public int currentCoins = 0;

    // The TextMeshPro text that displays the coin count.
    public TextMeshProUGUI coinText;

    // Optional TextMeshPro text that displays the current floor.
    public TextMeshProUGUI floorText;

    void Start()
    {
        // Restore coins carried over from the previous floor.
        currentCoins = RunState.Coins;

        // Show the starting coin amount on the UI.
        UpdateCoinUI();

        if (floorText != null)
            floorText.text = "Floor: " + RunState.Floor;
    }

    // Add coins to the player's total.
    public void AddCoins(int amount)
    {
        // Increase the coin count.
        currentCoins += amount;
        RunState.Coins = currentCoins;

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
