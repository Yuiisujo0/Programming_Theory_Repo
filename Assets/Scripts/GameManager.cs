using UnityEngine;

public class GameManager : MonoBehaviour
{
    public SpawnManager spawnManager;

    public void StartGame()
    {
        // Allow the player to move
        PlayerController.canMove = true;

        // Start spawning collectibles / enemies
        if (spawnManager != null)
            spawnManager.BeginSpawning();
        else
            Debug.LogWarning("SpawnManager reference not set on GameStarter!");
    }
}
