using System;
using UnityEngine;

public static class GameManager
{
    private static bool _isInventoryOpen = false;
    private static bool _isPlayerDaed = false;
    private static bool _isGamePaused = false;

    public static bool IsInventoryOpen => _isInventoryOpen;
    public static bool IsPlayerDead => _isPlayerDaed;
    public static bool IsGamePaused => _isGamePaused;

    public static event Action<bool> OnInventoryUpdate;
    public static event Action<bool> OnPlayerLiveStatusUpdate;
    public static event Action<bool> OnGamePaused;

    public static void InventoryUpdate(bool isInventoryOpen)
    {
        _isInventoryOpen = isInventoryOpen;
        OnInventoryUpdate?.Invoke(isInventoryOpen);
    }
    public static void PlayerLiveStatusUpdate(bool playerIsDaed)
    {
        _isPlayerDaed = playerIsDaed;
        OnPlayerLiveStatusUpdate?.Invoke(playerIsDaed);
    }
    public static void GameStateUpdate(bool isGamePaused)
    {
        _isGamePaused = isGamePaused;
        OnGamePaused?.Invoke(isGamePaused);
    }
}
