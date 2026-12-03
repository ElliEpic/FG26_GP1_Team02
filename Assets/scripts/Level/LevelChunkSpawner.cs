using UnityEngine;

public class LevelChunkSpawner : MonoBehaviour
{
    public GameObject[] LevelChunkPrefabs;
    public Transform[] spawnPoints;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnRandomAtAllPoints();
    }

    public void SpawnRandomAtAllPoints()
    {
        if (LevelChunkPrefabs.Length == 0 || spawnPoints.Length == 0) return;

        foreach (Transform point in spawnPoints)
        {
            int randomPrefabIndex = Random.Range(0, LevelChunkPrefabs.Length);
            GameObject chosenPrefab = LevelChunkPrefabs[randomPrefabIndex];

            Instantiate(chosenPrefab, point.position, point.rotation);
        }
    }
}
