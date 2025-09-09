using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] objectsToSpawn; // assign in Inspector
    public float spawnInterval = 2f;
    public float spawnRadius = 10f;

    void Start()
    {
        InvokeRepeating("SpawnObject", 1f, spawnInterval);
    }

    void SpawnObject()
    {
        int randIndex = Random.Range(0, objectsToSpawn.Length);
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRadius, spawnRadius), 1, Random.Range(-spawnRadius, spawnRadius));
        Instantiate(objectsToSpawn[randIndex], spawnPos, Quaternion.identity);
    }
}

