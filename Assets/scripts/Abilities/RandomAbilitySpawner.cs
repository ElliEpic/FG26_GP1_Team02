using UnityEngine;

public class RandomAbilitySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] abilities;
    [SerializeField] private GameObject abilitySpawnPoint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RollRandomAbility();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RollRandomAbility()
    {
        int randomIndex = Random.Range(0, abilities.Length);
        GameObject selectedAbility = abilities[randomIndex];
        Instantiate(selectedAbility, abilitySpawnPoint.transform.position, Quaternion.identity);
    }
}
