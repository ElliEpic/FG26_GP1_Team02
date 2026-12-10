using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerBoost : MonoBehaviour
{
    [SerializeField, Min(0)] private int boostsRemaining = 3;
    [SerializeField, Min(0f)] private float boostSpeed = 10f;
    [SerializeField, Min(0f)] private float boostDuration = 0.5f;
    [SerializeField, Min(0f)] private float cooldown = 5f;
    private InputAction boostAction;
    private PlayerMovement movement;
    private float boostEndTime;
    private float nextBoostTime;

    internal float GetSpeedBonus()
    {
        if (isActiveAndEnabled && Time.time < boostEndTime)
        {
            return boostSpeed;
        }

        return 0f;
    }

    private void Start()
    {
        movement = GetComponent<PlayerMovement>();
        boostAction = GetComponent<PlayerInput>().actions.FindAction("Player/Boost");

        if (boostAction == null)
        {
            Debug.Log("Assign the input action asset containing Player/Boost.");
            enabled = false;
        }
    }

    private void OnDisable()
    {
        boostEndTime = 0f;
    }
    
    private void Update()
    {
        // ASSIGNMENT 5: Add an early return when the race is locked OR paused.
        // Hints: movement.RaceLocked, Time.timeScale, and a null check for movement.
        // Update still runs when timeScale is zero, so this check matters.
        // Test that B does not consume any boosts during the countdown or pause.
        if (boostAction.WasPressedThisFrame() && boostsRemaining > 0 && Time.time >= nextBoostTime)
        {
            boostsRemaining--;
            boostEndTime = Time.time + boostDuration;
            nextBoostTime = Time.time + cooldown;
        }
    }

    public void AddBoost()
    {
        boostsRemaining++;
    }
    
    public int GetBoostCount()
    {
        return boostsRemaining;
    }
}
