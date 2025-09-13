using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] objectsToSpawn;
    public float spawnInterval = 2f;
    public float spawnRadius = 10f;

    private bool spawning = false;

    void Awake()
    {
        Debug.Log($"[SpawnManager] Awake on object '{gameObject.name}' in scene '{gameObject.scene.name}'", this);
    }

    void OnEnable()
    {
        Debug.Log($"[SpawnManager] OnEnable on '{gameObject.name}'", this);
    }

    void Start()
    {
        Debug.Log($"[SpawnManager] Start on '{gameObject.name}'", this);
    }

    void SpawnObject()
    {
        Debug.Log($"[SpawnManager] >>> SpawnObject called on '{gameObject.name}'", this);
        int randIndex = Random.Range(0, objectsToSpawn.Length);
        Vector3 spawnPos = new Vector3(
            Random.Range(-spawnRadius, spawnRadius),
            1,
            Random.Range(-spawnRadius, spawnRadius)
        );
        Instantiate(objectsToSpawn[randIndex], spawnPos, Quaternion.identity);
    }

    public void BeginSpawning()
    {
        Debug.Log($"[SpawnManager] BeginSpawning requested on '{gameObject.name}'", this);
        if (!spawning)
        {
            spawning = true;
            Debug.Log($"[SpawnManager] >>> InvokeRepeating about to start", this);
            InvokeRepeating(nameof(SpawnObject), 1f, spawnInterval);
        }
    }
}
