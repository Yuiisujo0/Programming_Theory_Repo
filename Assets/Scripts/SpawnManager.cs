using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] objectsToSpawn; // assign in Inspector
    public float spawnInterval = 2f;
    public float spawnRadius = 10f;

    private bool spawning = false; // <-- only spawn when this is true

    // Remove automatic spawning from Start()
    void Start() { }

    void SpawnObject()
    {
        int randIndex = Random.Range(0, objectsToSpawn.Length);
        Vector3 spawnPos = new Vector3(
            Random.Range(-spawnRadius, spawnRadius),
            1,
            Random.Range(-spawnRadius, spawnRadius)
        );
        Instantiate(objectsToSpawn[randIndex], spawnPos, Quaternion.identity);
    }

    // --- NEW: call this from your StartButton or GameManager ---
    public void BeginSpawning()
    {
        if (!spawning)
        {
            spawning = true;
            InvokeRepeating(nameof(SpawnObject), 1f, spawnInterval);
        }
    }
}
