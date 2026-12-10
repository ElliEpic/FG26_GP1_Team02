using System.Collections;
using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] cars;

    [SerializeField] private Transform xMax;
    [SerializeField] private Transform xMin;

    [SerializeField] private float ySpawnPosition;
    [SerializeField] private float zSpawnPosition;
    
    [SerializeField] private float spawnInterval = 0.75f;
    [SerializeField] private int amountOfCars = 3;
    public bool singleCarSpawn = false;
    private bool carsSpawned = false; // Flag to ensure cars are spawned only once when the player enters the trigger
    private Quaternion spawnRotation = Quaternion.Euler(0f, 180f, 0f);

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
            if (singleCarSpawn)
            {
                SpawnCar();
            }
            else
            {
                StartCoroutine(SpawnCars());
            }
        }
    }

    private void SpawnCar()
    {
        float xSpawnPosition = Random.Range(xMin.position.x, xMax.position.x);
        Vector3 spawnPosition = new Vector3(xSpawnPosition, ySpawnPosition, zSpawnPosition);

        int car = Random.Range(0, cars.Length);

        Instantiate(cars[car], spawnPosition, spawnRotation);
        AudioManager.Instance.PlayRandomPitchSFX("Car_Passing");
    }
    
    private IEnumerator SpawnCars()
    {
        for (int i = 0; i < amountOfCars; i++)
        {
            SpawnCar();
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
