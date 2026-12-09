using System.Collections.Generic;
using UnityEngine;

public class LevelChunkSpawner : MonoBehaviour
{ 
    [Header("Spawn Point of the first sections left edge")]
    public Transform spawnPoint;

    [Header("Prefabs for the sections")]
    public GameObject[] section1;
    public GameObject[] section2;
    public GameObject[] section3;
    public GameObject[] section4;
    public GameObject[] section5;
    
    void Start()
    {
        if (spawnPoint == null) return;

        Vector3 position = spawnPoint.position;
        position = SpawnRandomAtAllPoints(section1, 600f, position);
        position = SpawnRandomAtAllPoints(section2, 300f, position);
        // Section 3's pivot is at its left edge; compensate for the centre offset.
        position.x -= 300f;
        position = SpawnRandomAtAllPoints(section3, 600f, position);
        position.x += 300f; // Keep subsequent sections at their original positions.
        position = SpawnRandomAtAllPoints(section4, 300f, position);
        position = SpawnRandomAtAllPoints(section5, 600f, position);
    }

    public Vector3 SpawnRandomAtAllPoints(GameObject[] prefabs, float length, Vector3 position)
    {
        if (prefabs == null || prefabs.Length == 0) return position;

        int randomPrefabIndex = Random.Range(0, prefabs.Length);
        GameObject chosenPrefab = prefabs[randomPrefabIndex];

        position.x += length / 2f;
        Instantiate(chosenPrefab, position, Quaternion.identity, transform);
        position.x += length / 2f;
        
        return position;
    }
}
