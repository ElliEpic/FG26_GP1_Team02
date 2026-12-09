using UnityEngine;

public class AbilitySuperclass : MonoBehaviour
{
    protected GameObject affectedPlayer; // The player that picked up the ability

    protected PlayerUnphased playerUnphasedScript;
    
    void Awake()
    {

    }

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
        // !other.isTrigger makes collision work even if the ability has a trigger collider and the player has a physical collider
        if (other.gameObject.CompareTag("Player") && !other.isTrigger)
        {
            affectedPlayer = other.gameObject;

            ApplyAbilityEffect();

            Destroy(gameObject);
        }
    }

    protected virtual void ApplyAbilityEffect() { }
}
