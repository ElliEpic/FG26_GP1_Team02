using UnityEngine;


[DefaultExecutionOrder(-1)] // Build level before other scripts with the default execution order call upon their Start().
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
        position = SpawnRandomAtAllPoints(section1, position);
        position = SpawnRandomAtAllPoints(section2, position);
        position = SpawnRandomAtAllPoints(section3, position);
        position = SpawnRandomAtAllPoints(section4, position);
        position = SpawnRandomAtAllPoints(section5, position);
    }

    public Vector3 SpawnRandomAtAllPoints(GameObject[] prefabs, Vector3 position)
    {
        if (prefabs == null || prefabs.Length == 0) return position;

        int randomPrefabIndex = Random.Range(0, prefabs.Length);
        GameObject chosenPrefab = prefabs[randomPrefabIndex];

        if (chosenPrefab == null) return position;
        
        GameObject chunk = Instantiate(chosenPrefab, position, Quaternion.identity, transform);
        
        Transform leftEdge = chunk.transform.Find("LeftEdge");
        Transform rightEdge = chunk.transform.Find("RightEdge");

        if (leftEdge == null || rightEdge == null)
        {
            Debug.Log(chosenPrefab.name + " needs LeftEdge and RightEdge children.", this);
            Destroy(chunk);
            return position;
        }

        chunk.transform.position += position - leftEdge.position;

        return rightEdge.position;
    }
}
