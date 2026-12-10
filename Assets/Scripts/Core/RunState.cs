using UnityEngine;

// Run state that survives scene reloads (Portal reloads the scene for each new floor).
// ponytail: plain static fields instead of a DontDestroyOnLoad GameManager; enough for one run.
// Upgrade to a GameManager object if this ever needs events, saving to disk, or Inspector tuning.
public static class RunState
{
    public static int Coins;
    public static float Health = -1f; // -1 means "not set yet": start at max health.
    public static int Floor = 1;
    public static bool IsGameOver;

    // Back to a fresh run. Also runs on entering Play Mode, so values never leak
    // between play sessions when Domain Reload is disabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Coins = 0;
        Health = -1f;
        Floor = 1;
        IsGameOver = false;
    }
}
