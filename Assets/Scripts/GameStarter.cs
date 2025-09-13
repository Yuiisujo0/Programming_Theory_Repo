using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameStarter : MonoBehaviour
{
    private void Start()
    {
        // Start a coroutine so we wait one frame for all objects to load
        StartCoroutine(EnableGameplay());
    }

    IEnumerator EnableGameplay()
    {
        yield return null; // wait 1 frame

        // ✅ Find the SpawnManager in this scene
        SpawnManager spawner = FindObjectOfType<SpawnManager>();
        if (spawner != null)
        {
            spawner.BeginSpawning();
        }
        else
        {
            Debug.LogError("SpawnManager not found in My Game scene!");
        }

        // ✅ Allow player movement
        PlayerController.canMove = true;
        Debug.Log("Gameplay enabled: movement + spawning");
    }
}
