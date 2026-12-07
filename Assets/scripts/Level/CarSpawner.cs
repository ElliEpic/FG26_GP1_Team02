using System.Collections;
using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] private GameObject car;

    [SerializeField] private float xMin;
    [SerializeField] private float xMax;
    [SerializeField] private float ySpawnPosition;
    [SerializeField] private float zSpawnPosition;
    private float spawnInterval = 0.75f;

    private bool carsSpawned = false; // Flag to ensure cars are spawned only once when the player enters the trigger

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !other.isTrigger && !carsSpawned)
        {
            carsSpawned = true;

            StartCoroutine(SpawnCars());
        }
    }

    private IEnumerator SpawnCars()
    {
        for (int i = 0; i < 3; i++)
        {
            float xSpawnPosition = Random.Range(xMin, xMax);
            Vector3 spawnPosition = new Vector3(xSpawnPosition, ySpawnPosition, zSpawnPosition);

            Instantiate(car, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
